
const datasetColorKeys = ['school', 'similarSchools', 'localAuthority', 'england'];
const supportedPointStyles = new Set(['triangle', 'circle', 'rect', 'rectRot']);

const CHART_CONFIG = {
    defaults: {
        axisSuffix: '%',
        maxDevicePixelRatio: 2,
        resizeDebounceMs: 100,
        labelWrapChars: 15,
        mobileLabelWrapChars: 12,
        mobileBreakpoint: '(max-width: 40.0625em)'
    },
    legend: {
        position: 'bottom',
        pointStyle: 'circle',
        box: {
            width: 10,
            height: 10
        },
        padding: 16
    },
    line: {
        width: {
            major: 2,
            minor: 1
        },
        axis: {
            grace: '5%'
        },
        series: {
            tension: 0.2,
            pointRadius: 5,
            pointHoverRadius: 6
        },
        datalabels: {
            anchor: 'end',
            align: 'right',
            offset: 10,
            endOnly: true
        },
        layout: {
            topPadding: 24,
            rightPaddingWithDatalabels: 100
        }
    },
    bar: {
        width: {
            major: 2,
            minor: 1
        },
        labels: {
            yTickPadding: 10,
            yAxisWidthPadding: 16,
            noDataOffset: 12,
            baseContainerHeight: 260,
            rowHeight: 70,
            lineHeight: 18
        },
        layout: {
            leftPadding: 8,
            mobileLeftPadding: 20,
            // Diverging (progress score) charts fit the axis tightly to the data, so leave room for value
            // labels that sit just past a bar near the right-hand edge.
            divergingRightPadding: 40,
            // Minimum space between value-axis tick labels when thinning diverging axis ticks.
            minTickLabelGap: 12
        },
        dataset: {
            borderWidth: 1,
            barThickness: 'flex',
            maxBarThickness: 70,
            minBarLength: 3,
            categoryPercentage: 0.8,
            barPercentage: 0.9
        },
        datalabels: {
            anchor: 'end',
            smallValueAlign: 'right',
            // Negative (diverging) bars grow leftwards from 0, so labels that don't fit inside go to the left.
            smallNegativeValueAlign: 'left',
            defaultAlign: 'start',
            mobileInsideThresholdRatio: 0.4,
            defaultOffset: 10,
            smallValueOffset: 6,
            fontWeight: 'bold'
        },
        noData: {
            text: 'No available data'
        }
    },
    fallbacks: {
        legendBoxColor: '#6f777b'
    }
};

const charts = {};
const chartInteractionState = new WeakMap();

function gdsVars(canvas) {
    const s = getComputedStyle(canvas);

    const colorDefaults = {
        school: s.getPropertyValue('--chart-color-school').trim(),
        similarSchools: s.getPropertyValue('--chart-color-similar-schools').trim() || s.getPropertyValue('--chart-color-comparator').trim(),
        localAuthority: s.getPropertyValue('--chart-color-local-authority').trim(),
        england: s.getPropertyValue('--chart-color-england').trim(),
        fallback: s.getPropertyValue('--chart-color-fallback').trim()
    };

    return {
        fontFamily: s.getPropertyValue('--gds-font-family').trim(),
        fontSize: parseInt(s.getPropertyValue('--gds-font-size')),
        text: s.getPropertyValue('--gds-text'),
        grey: s.getPropertyValue('--gds-grey'),
        gridMinor: s.getPropertyValue('--gds-grid-minor').trim(),
        gridMajor: s.getPropertyValue('--gds-grid-major').trim(),
        gridX: s.getPropertyValue('--gds-grid-x').trim(),
        onBarLabel: s.getPropertyValue('--gds-on-bar-label').trim(),
        labelBg: s.getPropertyValue('--gds-label-bg'),
        labelBorder: s.getPropertyValue('--gds-label-border'),
        labelPadding: parseInt(s.getPropertyValue('--gds-label-padding')),
        colorDefaults
    };
}

function resolveColorConfig(rawColors, gdsStyles) {
    const defaults = gdsStyles.colorDefaults;

    if (Array.isArray(rawColors)) {
        const byKey = {
            school: rawColors[0] || defaults.school,
            similarSchools: rawColors[1] || defaults.similarSchools,
            localAuthority: rawColors[2] || defaults.localAuthority,
            england: rawColors[3] || rawColors[2] || defaults.england,
            fallback: defaults.fallback
        };

        return {
            byKey,
            palette: rawColors.length ? rawColors : [byKey.school, byKey.similarSchools, byKey.localAuthority, byKey.england]
        };
    }

    if (rawColors && typeof rawColors === 'object') {
        const byKey = {
            school: rawColors.school || defaults.school,
            similarSchools: rawColors.similarSchools || rawColors.comparator || defaults.similarSchools,
            localAuthority: rawColors.localAuthority || defaults.localAuthority,
            england: rawColors.england || defaults.england,
            fallback: defaults.fallback
        };

        return {
            byKey,
            palette: Object.values(byKey).filter((_, i) => i < 4)
        };
    }

    const byKey = {
        school: defaults.school,
        similarSchools: defaults.similarSchools,
        localAuthority: defaults.localAuthority,
        england: defaults.england,
        fallback: defaults.fallback
    };

    return {
        byKey,
        palette: [byKey.school, byKey.similarSchools, byKey.localAuthority, byKey.england]
    };
}

function getBarLabelText(value, axisSuffix) {
    if (value === null || value === undefined || Number.isNaN(value)) {
        return '';
    }

    return `${value}${axisSuffix}`;
}

// `margin` is the space needed around the label inside the bar (default: the inside offset on both sides).
function canBarFitLabel(ctx, axisSuffix, margin = CHART_CONFIG.bar.datalabels.defaultOffset * 2) {
    const value = ctx.dataset.data[ctx.dataIndex];
    if (value === null || value === undefined || Number.isNaN(value)) {
        return false;
    }

    const xScale = ctx.chart?.scales?.x;
    const canvasContext = ctx.chart?.ctx;
    if (!xScale || !canvasContext) {
        return true;
    }

    const axisMin = typeof xScale.min === 'number' ? xScale.min : 0;
    const axisMax = typeof xScale.max === 'number' ? xScale.max : 0;
    const baseValue = axisMin > 0 && value >= axisMin && axisMax > axisMin
        ? axisMin
        : 0;
    const barLength = Math.abs(xScale.getPixelForValue(value) - xScale.getPixelForValue(baseValue));
    const font = Chart.helpers.toFont(ctx.chart.options?.plugins?.datalabels?.font);

    canvasContext.save();
    canvasContext.font = font.string;
    const labelWidth = canvasContext.measureText(getBarLabelText(value, axisSuffix)).width;
    canvasContext.restore();

    return barLength >= labelWidth + margin;
}

function isMobileViewport() {
    return window.matchMedia(CHART_CONFIG.defaults.mobileBreakpoint).matches;
}

function getLabelWrapChars() {
    return isMobileViewport()
        ? CHART_CONFIG.defaults.mobileLabelWrapChars
        : CHART_CONFIG.defaults.labelWrapChars;
}

function getBarChartLeftPadding() {
    return isMobileViewport()
        ? CHART_CONFIG.bar.layout.mobileLeftPadding
        : CHART_CONFIG.bar.layout.leftPadding;
}

function isLargeEnoughForInsideLabel(value, ctx) {
    if (value === null || value === undefined || Number.isNaN(value)) {
        return false;
    }

    const xScale = ctx.chart?.scales?.x;
    const axisMin = xScale?.min ?? 0;
    const axisMax = xScale?.max ?? 0;
    const axisRange = axisMax - axisMin;

    if (axisRange <= 0) {
        return true;
    }

    // Bars start at the axis minimum when it is above 0 (e.g. scaled scores), otherwise at 0.
    // Measuring from 0 keeps negative (diverging) bars working.
    const baseline = axisMin > 0 ? axisMin : 0;

    return (Math.abs(value - baseline) / axisRange) >= CHART_CONFIG.bar.datalabels.mobileInsideThresholdRatio;
}

function isNegativeBar(ctx) {
    return ctx.dataset.data[ctx.dataIndex] < 0;
}

// Whether there is room for a negative bar's label to the left of the bar, inside the chart area.
// Further left are the school names, which the label would overlap.
function hasRoomLeftOfNegativeBar(ctx, axisSuffix) {
    const value = ctx.dataset.data[ctx.dataIndex];
    const xScale = ctx.chart?.scales?.x;
    const chartArea = ctx.chart?.chartArea;
    const canvasContext = ctx.chart?.ctx;
    if (!xScale || !chartArea || !canvasContext) {
        return true;
    }

    const font = Chart.helpers.toFont(ctx.chart.options?.plugins?.datalabels?.font);
    canvasContext.save();
    canvasContext.font = font.string;
    const labelWidth = canvasContext.measureText(getBarLabelText(value, axisSuffix)).width;
    canvasContext.restore();

    const room = xScale.getPixelForValue(value) - chartArea.left;
    return room >= labelWidth + CHART_CONFIG.bar.datalabels.smallValueOffset;
}

function isBarLabelInside(ctx, axisSuffix, barLabelAlign) {
    if (barLabelAlign) {
        return barLabelAlign === CHART_CONFIG.bar.datalabels.defaultAlign;
    }

    const fits = canBarFitLabel(ctx, axisSuffix);

    // A negative bar's label goes outside to the left; if there's no room there, keep it inside the bar
    // whenever it fits (with a smaller margin on the bar's end), rather than letting it overlap the school names.
    if (isNegativeBar(ctx)
        && !hasRoomLeftOfNegativeBar(ctx, axisSuffix)
        && canBarFitLabel(ctx, axisSuffix, CHART_CONFIG.bar.datalabels.defaultOffset + CHART_CONFIG.bar.datalabels.smallValueOffset)) {
        return true;
    }

    if (isMobileViewport()) {
        return isLargeEnoughForInsideLabel(ctx.dataset.data[ctx.dataIndex], ctx) && fits;
    }

    return fits;
}

// chartjs-plugin-datalabels treats a horizontal bar's 'end' anchor as its right-hand edge whatever the
// bar's direction. Negative (diverging) bars grow leftwards from 0, so they anchor at 'start' (the bar's
// tip) and place the label to the right (inside the bar) or to the left (outside the bar).
function getBarLabelAnchor(ctx) {
    return isNegativeBar(ctx) ? 'start' : CHART_CONFIG.bar.datalabels.anchor;
}

function getBarLabelAlignment(ctx, axisSuffix, barLabelAlign) {
    const inside = isBarLabelInside(ctx, axisSuffix, barLabelAlign);

    if (isNegativeBar(ctx)) {
        return inside ? 'right' : CHART_CONFIG.bar.datalabels.smallNegativeValueAlign;
    }

    if (barLabelAlign) {
        return barLabelAlign;
    }

    return inside
        ? CHART_CONFIG.bar.datalabels.defaultAlign
        : CHART_CONFIG.bar.datalabels.smallValueAlign;
}

function getBarLabelColor(ctx, gdsStyles, axisSuffix, barLabelAlign) {
    return isBarLabelInside(ctx, axisSuffix, barLabelAlign)
        ? gdsStyles.onBarLabel
        : gdsStyles.text;
}

function getBarLabelOffset(ctx, axisSuffix, barLabelAlign) {
    return isBarLabelInside(ctx, axisSuffix, barLabelAlign)
        ? CHART_CONFIG.bar.datalabels.defaultOffset
        : CHART_CONFIG.bar.datalabels.smallValueOffset;
}

function buildExplicitTicks(axisMin, axisMax, stepSize) {
    if (axisMin === null || axisMax === null || !stepSize) {
        return undefined;
    }

    // Same ticks as stepping from min while value <= max; the small epsilon absorbs float error.
    const tickCount = Math.floor(((axisMax - axisMin) / stepSize) + 1e-9);

    return function (axis) {
        const ticks = [];
        // Calculate each tick from its index rather than repeatedly adding the step, so fractional
        // steps (e.g. 0.5 for progress scores) don't build up floating point error such as 0.6000000000000001.
        for (let i = 0; i <= tickCount; i++) {
            ticks.push({ value: roundTickValue(axisMin + (i * stepSize)) });
        }
        axis.ticks = ticks;
    };
}

// Progress score axes always cross 0, and 0 is the tick that matters most. Chart.js's autoSkip
// thins ticks counting from the left edge, which can drop 0 on narrow screens (e.g. -25, -15, -5, 5).
// Instead, keep every k-th tick counting out from 0, choosing the smallest k whose labels fit.
function buildZeroAnchoredTicks(axisMin, axisMax, stepSize) {
    const buildAll = buildExplicitTicks(axisMin, axisMax, stepSize);
    if (!buildAll) {
        return undefined;
    }

    return function (axis) {
        buildAll(axis);
        const allTicks = axis.ticks;
        const width = axis.width || axis.maxWidth;
        if (!width || allTicks.length <= 2) {
            return;
        }

        const ctx = axis.ctx;
        ctx.save();
        ctx.font = Chart.helpers.toFont(axis.options.ticks.font).string;
        const callback = axis.options.ticks.callback;
        const labelWidth = Math.max(...allTicks.map(t => ctx.measureText(String(callback ? callback(t.value) : t.value)).width));
        ctx.restore();

        const maxLabels = Math.max(2, Math.floor(width / (labelWidth + CHART_CONFIG.bar.layout.minTickLabelGap)));

        for (let k = 1; k <= allTicks.length; k++) {
            const kept = allTicks.filter(t => Math.round(t.value / stepSize) % k === 0);
            if (kept.length <= maxLabels) {
                axis.ticks = kept;
                return;
            }
        }
    };
}

function roundTickValue(value) {
    return Math.round(value * 1e6) / 1e6;
}

function getNumericSeriesValues(chartData) {
    if (!chartData || !Array.isArray(chartData.datasets)) {
        return [];
    }

    return chartData.datasets
        .flatMap(function (dataset) {
            return Array.isArray(dataset.data) ? dataset.data : [];
        })
        .filter(function (value) {
            return value !== null && value !== undefined && !Number.isNaN(Number(value));
        })
        .map(Number);
}

function getNiceStepSize(range) {
    if (!range || range <= 0) {
        return 1;
    }

    const roughStep = range / 4;
    const magnitude = Math.pow(10, Math.floor(Math.log10(roughStep)));
    const normalised = roughStep / magnitude;

    if (normalised <= 1) {
        return magnitude;
    }

    if (normalised <= 2) {
        return 2 * magnitude;
    }

    if (normalised <= 5) {
        return 5 * magnitude;
    }

    return 10 * magnitude;
}

function roundDownToStep(value, step) {
    return Math.floor(value / step) * step;
}

function roundUpToStep(value, step) {
    return Math.ceil(value / step) * step;
}

function getDynamicLineAxisConfig(chartData, axisSuffix, includeZero) {
    const values = getNumericSeriesValues(chartData);
    if (!values.length) {
        return null;
    }

    const rawMin = Math.min.apply(null, values);
    const rawMax = Math.max.apply(null, values);
    const range = rawMax - rawMin;
    const padding = range === 0
        ? Math.max(Math.abs(rawMax) * 0.1, axisSuffix === '%' ? 2 : 1)
        : Math.max(range * 0.2, axisSuffix === '%' ? 2 : 1);

    let min = rawMin - padding;
    let max = rawMax + padding;

    if (axisSuffix === '%') {
        min = Math.max(0, min);
        max = Math.min(100, max);
    }

    // Progress scores: keep 0 on the axis as the baseline, but don't pad past it into an empty
    // negative (or positive) area when every value is on one side of 0.
    if (includeZero) {
        if (rawMin >= 0) {
            min = 0;
        }
        if (rawMax <= 0) {
            max = 0;
        }
    }

    if (min === max) {
        max = min + (axisSuffix === '%' ? 4 : 2);
    }

    const step = getNiceStepSize(max - min);

    return {
        min: roundDownToStep(min, step),
        max: roundUpToStep(max, step),
        step
    };
}

function toFixedRoundedHalfAwayFromZero(value, decimals) {
    // Number.prototype.toFixed rounds based on the binary floating-point
    // representation of `value`, which can differ from the decimal value's
    // true nearest/rounded representation (e.g. (98.05).toFixed(1) === "98.0").
    // Rounding the absolute value (nudged by Number.EPSILON to correct for
    // float imprecision) and reapplying the sign matches the server-side
    // decimal rounding used for the table (0.0-style, half away from zero).
    const factor = Math.pow(10, decimals);
    const sign = value < 0 ? -1 : 1;
    const rounded = sign * Math.round((Math.abs(value) + Number.EPSILON) * factor) / factor;
    return rounded.toFixed(decimals);
}

// True when a value shows as zero once rounded for its label (e.g. 0.04 and -0.04 both show "0.0").
function roundsToZero(value, decimals) {
    if (value === null || value === undefined || Number.isNaN(Number(value))) {
        return false;
    }

    return Number(toFixedRoundedHalfAwayFromZero(Number(value), decimals)) === 0;
}

// Diverging (progress score) bar charts: a value whose label reads zero gets no bar, only its label
// next to the 0 line. Otherwise minBarLength and the axis scale draw a sliver of varying width, so
// two "0.0" labels could look different. The value is snapped to 0 so its label sits on the
// positive side of the 0 line, like any other small positive value.
function hideBarsThatRoundToZero(datasets, decimals) {
    datasets.forEach(dataset => {
        if (!Array.isArray(dataset.data)) {
            return;
        }

        dataset.data = dataset.data.map(value => roundsToZero(value, decimals) ? 0 : value);

        const isZeroBar = ctx => ctx.raw === 0;
        const background = dataset.backgroundColor;
        const border = dataset.borderColor;
        const borderWidth = dataset.borderWidth;
        const pick = (option, ctx) => Array.isArray(option) ? option[ctx.dataIndex % option.length] : option;

        dataset.backgroundColor = ctx => isZeroBar(ctx) ? 'transparent' : pick(background, ctx);
        dataset.hoverBackgroundColor = dataset.backgroundColor;
        if (border !== undefined) {
            dataset.borderColor = ctx => isZeroBar(ctx) ? 'transparent' : pick(border, ctx);
        }
        dataset.borderWidth = ctx => isZeroBar(ctx) ? 0 : (pick(borderWidth, ctx) ?? 0);
    });
}

function formatTooltipValue(value, axisSuffix, decimals) {
    if (value === null || value === undefined || Number.isNaN(Number(value))) {
        return 'No data';
    }

    const numericValue = Number(value);
    const formattedValue = decimals !== null && decimals !== undefined
        ? toFixedRoundedHalfAwayFromZero(numericValue, decimals)
        : numericValue;

    return `${formattedValue}${axisSuffix}`;
}

function getTooltipContainer(chart) {
    return chart.canvas.closest('.app-measure-chart-container') || chart.canvas.parentElement;
}

function getOrCreateHtmlTooltip(chart) {
    const container = getTooltipContainer(chart);
    if (!container) {
        return null;
    }

    let tooltip = container.querySelector(`.app-chart-tooltip[data-chart-id="${chart.canvas.id}"]`);
    if (!tooltip) {
        tooltip = document.createElement('div');
        tooltip.className = 'app-chart-tooltip';
        tooltip.setAttribute('data-chart-id', chart.canvas.id);
        tooltip.setAttribute('role', 'tooltip');
        tooltip.setAttribute('aria-hidden', 'true');

        const title = document.createElement('div');
        title.className = 'app-chart-tooltip__title';
        tooltip.appendChild(title);

        const body = document.createElement('div');
        body.className = 'app-chart-tooltip__body';
        tooltip.appendChild(body);

        container.appendChild(tooltip);
    }

    return tooltip;
}

function hideAllHtmlTooltips() {
    document.querySelectorAll('.app-chart-tooltip--visible').forEach(function (tooltip) {
        tooltip.classList.remove('app-chart-tooltip--visible');
        tooltip.setAttribute('aria-hidden', 'true');
    });
}

function getChartInteractionState(chart) {
    if (!chartInteractionState.has(chart)) {
        chartInteractionState.set(chart, {
            activeDataIndex: null,
            suppressTooltip: false
        });
    }

    return chartInteractionState.get(chart);
}

function hideHtmlTooltip(chart) {
    const tooltip = getOrCreateHtmlTooltip(chart);
    if (!tooltip) {
        return;
    }

    tooltip.classList.remove('app-chart-tooltip--visible');
    tooltip.setAttribute('aria-hidden', 'true');
}

function isLineChart(chart) {
    return chart?.config?.type === 'line';
}

function clearChartTooltip(chart, updateChart = true) {
    if (!isLineChart(chart)) {
        return;
    }

    const state = getChartInteractionState(chart);
    state.activeDataIndex = null;
    chart.setActiveElements([]);

    if (chart.tooltip?.setActiveElements) {
        chart.tooltip.setActiveElements([], { x: 0, y: 0 });
    }

    hideHtmlTooltip(chart);

    if (updateChart) {
        chart.update();
    }
}

function suppressChartTooltip(chart) {
    if (!isLineChart(chart)) {
        return;
    }

    const state = getChartInteractionState(chart);
    state.suppressTooltip = true;
    clearChartTooltip(chart);
}

function getLineChartPointCount(chart) {
    return Array.isArray(chart?.data?.labels) ? chart.data.labels.length : 0;
}

function showLineChartTooltip(chart, dataIndex) {
    if (!isLineChart(chart)) {
        return;
    }

    const pointCount = getLineChartPointCount(chart);
    if (pointCount === 0 || dataIndex < 0 || dataIndex >= pointCount) {
        return;
    }

    const state = getChartInteractionState(chart);
    state.activeDataIndex = dataIndex;
    state.suppressTooltip = false;

    const activeElements = chart.data.datasets
        .map(function (_, datasetIndex) {
            return { datasetIndex, index: dataIndex };
        });
    const firstPoint = chart.getDatasetMeta(0)?.data?.[dataIndex];
    const position = firstPoint?.getProps(['x', 'y'], true) || { x: 0, y: 0 };

    chart.setActiveElements(activeElements);

    if (chart.tooltip?.setActiveElements) {
        chart.tooltip.setActiveElements(activeElements, position);
    }

    chart.update();
}

function renderHtmlTooltip(context, axisSuffix, tooltipDecimals) {
    const { chart, tooltip } = context;
    const tooltipElement = getOrCreateHtmlTooltip(chart);

    if (!tooltipElement) {
        return;
    }

    if (getChartInteractionState(chart).suppressTooltip) {
        tooltipElement.classList.remove('app-chart-tooltip--visible');
        tooltipElement.setAttribute('aria-hidden', 'true');
        return;
    }

    if (!tooltip || tooltip.opacity === 0) {
        tooltipElement.classList.remove('app-chart-tooltip--visible');
        tooltipElement.setAttribute('aria-hidden', 'true');
        return;
    }

    const titleElement = tooltipElement.querySelector('.app-chart-tooltip__title');
    const bodyElement = tooltipElement.querySelector('.app-chart-tooltip__body');

    if (!titleElement || !bodyElement) {
        return;
    }

    titleElement.textContent = tooltip.title?.[0] ?? '';
    bodyElement.innerHTML = '';

    tooltip.dataPoints.forEach(function (point) {
        const row = document.createElement('div');
        row.className = 'app-chart-tooltip__row';

        const marker = document.createElement('span');
        marker.className = 'app-chart-tooltip__marker';
        marker.style.backgroundColor = point.dataset.borderColor || point.dataset.backgroundColor || CHART_CONFIG.fallbacks.legendBoxColor;
        applyMarkerStyle(marker, point.dataset.pointStyle);

        const label = document.createElement('span');
        label.className = 'app-chart-tooltip__label';
        label.textContent = point.dataset.label || '';

        const value = document.createElement('span');
        value.className = 'app-chart-tooltip__value';
        value.textContent = formatTooltipValue(point.parsed.y, axisSuffix, tooltipDecimals);

        row.appendChild(marker);
        row.appendChild(label);
        row.appendChild(value);
        bodyElement.appendChild(row);
    });

    tooltipElement.classList.add('app-chart-tooltip--visible');
    tooltipElement.setAttribute('aria-hidden', 'false');

    const container = getTooltipContainer(chart);
    if (!container) {
        return;
    }

    const canvasRect = chart.canvas.getBoundingClientRect();
    const containerRect = container.getBoundingClientRect();
    const tooltipWidth = tooltipElement.offsetWidth;
    const gap = 16;
    const pointLeft = canvasRect.left - containerRect.left + tooltip.caretX;
    const rightCandidate = pointLeft + gap;
    const leftCandidate = pointLeft - tooltipWidth - gap;
    const containerWidth = container.clientWidth;
    const hasRoomOnRight = rightCandidate + tooltipWidth <= containerWidth - gap;
    const left = hasRoomOnRight
        ? rightCandidate
        : Math.max(gap, leftCandidate);
    const top = canvasRect.top - containerRect.top + tooltip.caretY;

    tooltipElement.style.left = `${left}px`;
    tooltipElement.style.top = `${top}px`;
}

function initializeLineChartAccessibility(chart) {
    if (!isLineChart(chart)) {
        return;
    }

    const canvas = chart.canvas;
    canvas.setAttribute('tabindex', '0');
    canvas.setAttribute(
        'aria-label',
        'Interactive line chart. Use the left and right arrow keys to move between data points. Press Escape to dismiss the tooltip.'
    );

    canvas.onkeydown = function (event) {
        const key = event.key;
        const pointCount = getLineChartPointCount(chart);
        const state = getChartInteractionState(chart);

        if (key === 'Escape') {
            event.preventDefault();
            suppressChartTooltip(chart);
            return;
        }

        if (!pointCount) {
            return;
        }

        let nextIndex = state.activeDataIndex;

        if (key === 'ArrowLeft' || key === 'ArrowDown') {
            event.preventDefault();
            nextIndex = nextIndex === null ? pointCount - 1 : Math.max(0, nextIndex - 1);
        } else if (key === 'ArrowRight' || key === 'ArrowUp') {
            event.preventDefault();
            nextIndex = nextIndex === null ? 0 : Math.min(pointCount - 1, nextIndex + 1);
        } else if (key === 'Home') {
            event.preventDefault();
            nextIndex = 0;
        } else if (key === 'End') {
            event.preventDefault();
            nextIndex = pointCount - 1;
        } else {
            return;
        }

        showLineChartTooltip(chart, nextIndex);
    };

    canvas.onblur = function () {
        const state = getChartInteractionState(chart);
        state.suppressTooltip = false;
        clearChartTooltip(chart);
    };

    canvas.onmouseleave = function () {
        const state = getChartInteractionState(chart);
        state.suppressTooltip = false;
        hideHtmlTooltip(chart);
    };
}

function dismissVisibleTooltips() {
    Object.values(charts).forEach(function (chart) {
        if (!isLineChart(chart)) {
            return;
        }

        const tooltipElement = getOrCreateHtmlTooltip(chart);
        if (tooltipElement?.classList.contains('app-chart-tooltip--visible')) {
            suppressChartTooltip(chart);
        }
    });
}

function buildChartOptions(type, gdsStyles, axisStep, axisSuffix, axisMin, axisMax, axisAutoSkip, showLegend, showDataLabels, showXGrid, barLabelAlign, dynamicLineAxis, tooltipDecimals, diverging) {
    const common = {
        responsive: true,
        maintainAspectRatio: false,
        devicePixelRatio: Math.min(window.devicePixelRatio || 1, CHART_CONFIG.defaults.maxDevicePixelRatio)
    };

    const fonts = {
        family: gdsStyles.fontFamily,
        size: gdsStyles.fontSize
    };

    const resolvedAxisMin = dynamicLineAxis ? dynamicLineAxis.min : axisMin;
    const resolvedAxisMax = dynamicLineAxis ? dynamicLineAxis.max : axisMax;
    const stepSize = dynamicLineAxis ? dynamicLineAxis.step : axisStep;
    const axisTickCount = resolvedAxisMin !== null && resolvedAxisMax !== null && stepSize
        ? Math.floor((resolvedAxisMax - resolvedAxisMin) / stepSize) + 1
        : undefined;
    const explicitTicks = buildExplicitTicks(resolvedAxisMin, resolvedAxisMax, stepSize);

    const legendOptions = {
        display: type === 'line' ? false : showLegend,
        position: CHART_CONFIG.legend.position,
        align: 'center',
        labels: {
            usePointStyle: true,
            pointStyle: CHART_CONFIG.legend.pointStyle,
            boxWidth: CHART_CONFIG.legend.box.width,
            boxHeight: CHART_CONFIG.legend.box.height,
            padding: CHART_CONFIG.legend.padding
        }
    };

    if (type === 'line') {
        return {
            ...common,
            interaction: {
                mode: 'index',
                intersect: false
            },
            layout: {
                padding: {
                    top: CHART_CONFIG.line.layout.topPadding,
                    right: showDataLabels ? CHART_CONFIG.line.layout.rightPaddingWithDatalabels : 0
                }
            },
            scales: {
                y: {
                    beginAtZero: !dynamicLineAxis,
                    min: resolvedAxisMin ?? undefined,
                    max: resolvedAxisMax ?? undefined,
                    grace: CHART_CONFIG.line.axis.grace,
                    afterBuildTicks: explicitTicks,
                    grid: {
                        display: true,
                        drawBorder: false,
                        color: (context) => {
                            return context.tick.value === 0 ? gdsStyles.gridMajor : gdsStyles.gridMinor;
                        },
                        lineWidth: (context) => {
                            return context.tick.value === 0 ? CHART_CONFIG.line.width.major : CHART_CONFIG.line.width.minor;
                        }
                    },
                    border: { display: false },
                    ticks: {
                        color: gdsStyles.text,
                        font: fonts,
                        autoSkip: axisAutoSkip,
                        stepSize: stepSize,
                        count: axisTickCount,
                        callback: (value) => `${value}${axisSuffix}`
                    }
                },
                x: {
                    title: { display: false },
                    ticks: {
                        color: gdsStyles.text,
                        font: fonts,
                        display: true
                    },
                    grid: {
                        display: showXGrid,
                        drawBorder: false,
                        color: gdsStyles.gridX
                    }
                }
            },
            animation: false,
            plugins: {
                tooltip: {
                    enabled: false,
                    external: function (context) {
                        renderHtmlTooltip(context, axisSuffix, tooltipDecimals);
                    },
                    callbacks: {
                        title: function (contexts) {
                            return contexts?.[0]?.label ?? '';
                        },
                        label: function (context) {
                            const label = context.dataset.label ? context.dataset.label + ': ' : '';
                            const value = context.parsed.y;
                            return `${label}${formatTooltipValue(value, axisSuffix, tooltipDecimals)}`;
                        }
                    }
                },
                legend: legendOptions,
                title: {
                    display: false,
                    font: fonts
                },
                datalabels: {
                    anchor: 'end',
                    align: CHART_CONFIG.line.datalabels.align,
                    offset: CHART_CONFIG.line.datalabels.offset,
                    color: gdsStyles.text,
                    font: fonts,
                    display: showDataLabels
                        ? function (ctx) {
                            return CHART_CONFIG.line.datalabels.endOnly
                                ? ctx.dataIndex === ctx.dataset.data.length - 1
                                : true;
                        }
                        : false,
                    formatter: function (value, context) {
                        return context.dataset.label;
                    },
                    clamp: true,
                    clip: false
                }
            }
        };
    }

    if (type === 'bar') {
        return {
            ...common,
            indexAxis: 'y',
            scales: {
                x: {
                    beginAtZero: true,
                    min: axisMin ?? undefined,
                    max: axisMax ?? undefined,
                    afterBuildTicks: diverging ? buildZeroAnchoredTicks(resolvedAxisMin, resolvedAxisMax, stepSize) : explicitTicks,
                    grid: {
                        display: true,
                        drawBorder: false,
                        color: (context) => {
                            return context.tick.value === 0 ? gdsStyles.gridMajor : gdsStyles.gridMinor;
                        },
                        lineWidth: (context) => {
                            return context.tick.value === 0 ? CHART_CONFIG.bar.width.major : CHART_CONFIG.bar.width.minor;
                        }
                    },
                    border: { display: false },
                    ticks: {
                        color: gdsStyles.text,
                        font: fonts,
                        // Diverging axes thin their own ticks around 0 (see buildZeroAnchoredTicks).
                        autoSkip: diverging ? false : axisAutoSkip,
                        ...(diverging ? { maxRotation: 0 } : {}),
                        stepSize: stepSize,
                        count: axisTickCount,
                        callback: (value) => `${value}${axisSuffix}`
                    }
                },
                y: {
                    afterFit: function (scale) {
                        scale.width += CHART_CONFIG.bar.labels.yAxisWidthPadding;
                    },
                    grid: {
                        display: false,
                        drawBorder: false
                    },
                    ticks: {
                        color: gdsStyles.text,
                        font: fonts,
                        callback: function (value) {
                            const label = this.getLabelForValue(value);
                            return wrapLabel(label.toString(), getLabelWrapChars());
                        },
                        padding: CHART_CONFIG.bar.labels.yTickPadding
                    }
                }
            },
            layout: {
                padding: {
                    left: getBarChartLeftPadding(),
                    right: diverging ? CHART_CONFIG.bar.layout.divergingRightPadding : 0
                }
            },
            animation: false,
            plugins: {
                tooltip: { enabled: false },
                legend: legendOptions,
                title: {
                    display: false,
                    font: fonts
                },
                datalabels: {
                    anchor: getBarLabelAnchor,
                    align: function (ctx) {
                        return getBarLabelAlignment(ctx, axisSuffix, barLabelAlign);
                    },
                    offset: function (ctx) {
                        return getBarLabelOffset(ctx, axisSuffix, barLabelAlign);
                    },
                    color: function (ctx) {
                        return getBarLabelColor(ctx, gdsStyles, axisSuffix, barLabelAlign);
                    },
                    font: {
                        ...fonts,
                        weight: CHART_CONFIG.bar.datalabels.fontWeight
                    },
                    display: showDataLabels,
                    formatter: function (value) {
                        if (!showDataLabels || value === null || value === undefined || Number.isNaN(value)) {
                            return null;
                        }
                        return `${value}${axisSuffix}`;
                    },
                    clamp: true,
                    clip: false
                }
            }
        };
    }

    return common;
}

const noDataBarLabelsPlugin = {
    id: 'noDataBarLabels',
    afterDraw(chart, args, pluginOptions) {
        if (chart.config.type !== 'bar' || !pluginOptions || !pluginOptions.enabled) {
            return;
        }

        const { ctx, scales, chartArea } = chart;
        const yScale = scales.y;
        const xScale = scales.x;

        if (!yScale || !xScale || !chartArea) {
            return;
        }

        const labels = chart.data.labels || [];
        const dataset = Array.isArray(chart.data.datasets) ? chart.data.datasets[0] : null;
        const values = dataset && Array.isArray(dataset.data) ? dataset.data : [];

        ctx.save();
        ctx.fillStyle = pluginOptions.color;
        ctx.font = pluginOptions.font;
        ctx.textAlign = 'left';
        ctx.textBaseline = 'middle';

        values.forEach((value, index) => {
            if (value !== null && value !== undefined && !Number.isNaN(value)) {
                return;
            }

            if (labels[index] === undefined) {
                return;
            }

            const y = yScale.getPixelForValue(index);
            const x = Math.max(chartArea.left + pluginOptions.offset, xScale.left + pluginOptions.offset);
            ctx.fillText(pluginOptions.text, x, y);
        });

        ctx.restore();
    }
};

function buildDatasets(type, chartData, colorConfig, barOptions) {
    if (type === 'line') {
        return chartData.datasets.map((ds, i) => {
            const keyedColor = colorConfig.byKey[datasetColorKeys[i]];
            const color = ds.borderColor || keyedColor || colorConfig.palette[i] || colorConfig.byKey.fallback;
            const pointStyle = normalizePointStyle(ds.pointStyle);
            return {
                label: ds.label,
                data: ds.data,
                borderColor: color,
                backgroundColor: ds.backgroundColor || color,
                fill: ds.fill ?? false,
                tension: ds.tension ?? CHART_CONFIG.line.series.tension,
                pointRadius: ds.pointRadius ?? CHART_CONFIG.line.series.pointRadius,
                pointHoverRadius: ds.pointHoverRadius ?? CHART_CONFIG.line.series.pointHoverRadius,
                pointBackgroundColor: ds.pointBackgroundColor || color,
                // Don't clip points to the chart area: when the axis starts or ends exactly on a value
                // (e.g. progress scores pinned to a 0 baseline), half the marker would be cut off.
                clip: false,
                ...ds,
                pointStyle,
                pointHoverStyle: ds.pointHoverStyle || pointStyle
            };
        });
    }

    if (type === 'bar') {
        const dataOptions = {
            ...CHART_CONFIG.bar.dataset
        };
        if (barOptions) {
            if (barOptions.barThickness !== null) {
                dataOptions.barThickness = barOptions.barThickness;
                dataOptions.maxBarThickness = barOptions.barThickness;
            }
            if (barOptions.categoryPercentage !== null) {
                dataOptions.categoryPercentage = barOptions.categoryPercentage;
            }
            if (barOptions.barPercentage !== null) {
                dataOptions.barPercentage = barOptions.barPercentage;
            }
        }
        if (Array.isArray(chartData.datasets)) {
            return chartData.datasets.map((ds, i) => ({
                label: ds.label,
                data: ds.data,
                backgroundColor: ds.backgroundColor || colorConfig.byKey[datasetColorKeys[i]] || colorConfig.palette[i] || colorConfig.byKey.fallback,
                ...dataOptions,
                ...ds
            }));
        }

        return [{
            data: chartData.data,
            backgroundColor: colorConfig.palette,
            ...dataOptions
        }];
    }
}

function resizeBarChartContainer(canvas, chartData) {
    const container = canvas.parentElement;
    const labels = Array.isArray(chartData.labels) ? chartData.labels : [];
    if (!container || labels.length === 0) {
        return;
    }

    const labelWrapChars = getLabelWrapChars();
    const maxWrappedLines = Math.max(...labels.map(label =>
        wrapLabel(label.toString(), labelWrapChars).length
    ));
    const rowHeight = CHART_CONFIG.bar.labels.rowHeight
        + Math.max(0, maxWrappedLines - 2) * CHART_CONFIG.bar.labels.lineHeight;
    const height = Math.max(
        CHART_CONFIG.bar.labels.baseContainerHeight,
        labels.length * rowHeight
    );

    container.style.height = `${height}px`;
}

function syncBarChartContainerHeight(chart) {
    if (chart?.config?.type !== 'bar') {
        return;
    }

    resizeBarChartContainer(chart.canvas, { labels: chart.data?.labels || [] });
}

function isYearByYearLineChart(canvas) {
    return canvas && (
        canvas.id.includes('yearbyyear-chart')
        || canvas.id.includes('year-by-year-chart')
    );
}

function initCharts(canvas) {
        if (charts[canvas.id]) {
            charts[canvas.id].destroy();
        }

        const gdsStyles = gdsVars(canvas);

        Chart.defaults.font.fontFamily = gdsStyles.fontFamily;
        Chart.defaults.font.size = gdsStyles.fontSize;
        Chart.defaults.color = gdsStyles.text;

        const chartData = JSON.parse(canvas.dataset.chart);
        const type = canvas.dataset.type;
        const showLegend = canvas.dataset.showLegend === "true";

        if (type === 'bar') {
            resizeBarChartContainer(canvas, chartData);
        }
        const showDataLabels = canvas.dataset.showDatalabels !== "false";
        const showXGrid = canvas.dataset.showXGrid === "true";
        // parseFloat, not parseInt, so fractional steps (e.g. 0.5 for progress scores) aren't truncated to 0
        const axisStep = canvas.dataset.axisStep
            ? parseFloat(canvas.dataset.axisStep)
            : CHART_CONFIG.defaults.axisStep;
        const axisMin = canvas.dataset.axisMin
            ? parseFloat(canvas.dataset.axisMin)
            : null;
        const axisMax = canvas.dataset.axisMax
            ? parseFloat(canvas.dataset.axisMax)
            : null;
        const axisAutoSkip = canvas.dataset.axisAutoSkip !== undefined
            ? canvas.dataset.axisAutoSkip !== "false"
            : undefined;
        const axisSuffix = canvas.dataset.axisSuffix !== undefined
            ? canvas.dataset.axisSuffix
            : CHART_CONFIG.defaults.axisSuffix;
        const labelDecimals = canvas.dataset.labelDecimals
            ? parseInt(canvas.dataset.labelDecimals, 10)
            : null;
        const tooltipDecimals = canvas.dataset.tooltipDecimals
            ? parseInt(canvas.dataset.tooltipDecimals, 10)
            : null;
        const axisIncludeZero = canvas.dataset.axisIncludeZero === "true";
        const diverging = type === 'bar' && axisIncludeZero;
        const dynamicLineAxis = type === 'line' && isYearByYearLineChart(canvas)
            ? getDynamicLineAxisConfig(chartData, axisSuffix, axisIncludeZero)
            : null;

        const rawColors = canvas.dataset.colors
            ? JSON.parse(canvas.dataset.colors)
            : null;
        const colorConfig = resolveColorConfig(rawColors, gdsStyles);

        const barThickness = canvas.dataset.barThickness
            ? parseInt(canvas.dataset.barThickness, 10)
            : null;
        const categoryPercentage = canvas.dataset.categoryPercentage
            ? parseFloat(canvas.dataset.categoryPercentage)
            : null;
        const barPercentage = canvas.dataset.barPercentage
            ? parseFloat(canvas.dataset.barPercentage)
            : null;

        const barLabelAlign = canvas.dataset.barLabelAlign || null;
        const showNoDataLabels = canvas.dataset.showNoDataLabels === 'true';

        const config = {
            type,
            data: {
                labels: chartData.labels,
                datasets: buildDatasets(type, chartData, colorConfig, {
                    barThickness,
                    categoryPercentage,
                    barPercentage
                })
            },
            options: buildChartOptions(
                type,
                gdsStyles,
                axisStep,
                axisSuffix,
                axisMin,
                axisMax,
                axisAutoSkip,
                showLegend,
                showDataLabels,
                showXGrid,
                barLabelAlign,
                dynamicLineAxis,
                tooltipDecimals,
                diverging),
            plugins: [
                ...(showDataLabels ? [ChartDataLabels] : []),
                noDataBarLabelsPlugin
            ]
        };

        config.options.plugins.noDataBarLabels = {
            enabled: type === 'bar' && showNoDataLabels,
            text: CHART_CONFIG.bar.noData.text,
            offset: CHART_CONFIG.bar.labels.noDataOffset,
            color: gdsStyles.text,
            font: `${gdsStyles.fontSize}px ${gdsStyles.fontFamily}`
        };

        if (type === 'bar' && labelDecimals !== null && config.options?.plugins?.datalabels) {
            config.options.plugins.datalabels.formatter = function (value) {
                if (!showDataLabels || value === null || value === undefined || Number.isNaN(value)) {
                    return null;
                }
                return `${toFixedRoundedHalfAwayFromZero(Number(value), labelDecimals)}${axisSuffix}`;
            };
        }

        if (diverging && labelDecimals !== null) {
            hideBarsThatRoundToZero(config.data.datasets, labelDecimals);
        }

        const chart = new Chart(canvas, config);
        charts[canvas.id] = chart;

        initializeLineChartAccessibility(chart);

        if (showLegend) {
            const legendContainer = type === 'line'
                ? ensureTopLegendContainer(canvas)
                : document.querySelector(`.chart-legend[data-chart-id="${canvas.id}"]`);
            if (legendContainer) {
                buildVerticalLegend(chart, legendContainer);
            }
        }
}

function wrapLabel(label, maxChars) {
    const words = label.split(' ');
    const lines = [];
    let line = '';

    words.forEach(word => {
        if ((line + word).length > maxChars) {
            lines.push(line.trim());
            line = word + ' ';
        } else {
            line += word + ' ';
        }
    });

    lines.push(line.trim());
    return lines;
}

function normalizePointStyle(pointStyle) {
    return supportedPointStyles.has(pointStyle) ? pointStyle : 'circle';
}

function applyMarkerStyle(marker, pointStyle) {
    marker.classList.add('app-chart-marker', `app-chart-marker--${normalizePointStyle(pointStyle)}`);
}

function buildVerticalLegend(chart, container) {
    container.innerHTML = '';

    const datasets = Array.isArray(chart.data.datasets)
        ? chart.data.datasets
        : [chart.data.datasets];

    const ul = document.createElement('ul');
    ul.classList.add('app-chart-legend');

    datasets.forEach(ds => {
        const li = document.createElement('li');
        li.classList.add('app-chart-legend__item');
        const box = document.createElement('span');
        box.classList.add('app-chart-legend__box');
        box.style.backgroundColor = ds.backgroundColor || ds.borderColor || CHART_CONFIG.fallbacks.legendBoxColor;
        applyMarkerStyle(box, ds.pointStyle);

        const label = document.createElement('span');
        label.classList.add('app-chart-legend__label');
        label.textContent = ds.label;

        li.appendChild(box);
        li.appendChild(label);
        ul.appendChild(li);
    });

    container.appendChild(ul);
}

function ensureTopLegendContainer(canvas) {
    const chartContainer = canvas.parentElement;
    const legendHost = chartContainer?.parentElement;
    if (!chartContainer || !legendHost) {
        return null;
    }

    let legendContainer = chartContainer.previousElementSibling;
    if (legendContainer?.getAttribute('data-chart-id') !== canvas.id || !legendContainer.classList.contains('chart-legend')) {
        legendContainer = null;
    }

    if (!legendContainer) {
        legendContainer = document.createElement('div');
        legendContainer.className = 'chart-legend chart-legend--top';
        legendContainer.setAttribute('data-chart-id', canvas.id);
        legendHost.insertBefore(legendContainer, chartContainer);
    }

    return legendContainer;
}

function adjustChartResize() {
    let resizeTimeout;
    window.addEventListener('resize', () => {
        clearTimeout(resizeTimeout);
        resizeTimeout = setTimeout(() => {
            Object.values(charts).forEach(chart => {
                const fontSizePx = gdsVars(chart.canvas).fontSize;

                syncBarChartContainerHeight(chart);

                if (chart.options.scales.x.ticks.font && typeof chart.options.scales.x.ticks.font !== 'function') {
                    chart.options.scales.x.ticks.font.size = fontSizePx;
                }

                if (chart.options.scales.y.ticks.font) {
                    chart.options.scales.y.ticks.font.size = fontSizePx;
                }

                if (chart.options.plugins.title.font) {
                    chart.options.plugins.title.font.size = fontSizePx;
                }

                if (chart.options.plugins.datalabels.font) {
                    chart.options.plugins.datalabels.font.size = fontSizePx;
                }

                chart.update();
            });
        }, CHART_CONFIG.defaults.resizeDebounceMs);
    });
}

function init(element) {
    element.querySelectorAll('.js-chart').forEach(initCharts);
}

function initAll() {
    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initAll);
        return;
    }

    document.querySelectorAll('.js-chart').forEach(initCharts);

    window.addEventListener('scroll', hideAllHtmlTooltips, { passive: true });
    window.addEventListener('resize', hideAllHtmlTooltips, { passive: true });
    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape') {
            dismissVisibleTooltips();
        }
    });

    adjustChartResize();
}

export {
    init,
    initAll
};
