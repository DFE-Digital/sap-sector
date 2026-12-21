export default function Suggester(options) {
    const {
        inputElementId,
        targetElementId,
        documentKey,
        suggestUrl,
    } = options;

    let abortController = new AbortController();

    const handleSuggest = async (query) => {
        const params = new URLSearchParams({
            queryPart: query,
        });

        const res = await fetch(suggestUrl + '?' + params.toString(), {
            redirect: "manual",
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
            signal: abortController.signal,
        });

        const response = (await res.json());
        if (!response.error) {
            return response;
        }

        return [];
    };

    const suggestHighlightRegex = /\*([^*]+)\*/g;

    const templates = {
        inputValue: itemFormatter,
        suggestion: (item) => {
            console.log('Suggestion item:', JSON.stringify(item, null, 2));
            if (item?.name) {
                const schoolName = item.name.replace(suggestHighlightRegex, "<strong>$1</strong>");
                const locationParts = [];
                if (item.town) {
                    locationParts.push(item.town);
                }
                if (item.addressStreet) {
                    locationParts.push(item.addressStreet);
                }
                if (item.addressPostcode) {
                    locationParts.push(item.addressPostcode);
                }
                if (locationParts.length > 0) {
                    const location = locationParts.join(', ');
                    return `<span class="autocomplete__option-name">${schoolName}</span>
                            <span class="autocomplete__option-hint">(${location})</span>`;
                }
                return item.name.replace(suggestHighlightRegex, "<b>$1</b>");
            } else {
                return "";
            }
        },
    };

    function itemFormatter(item) {
        return item?.name ? item.name.replace(suggestHighlightRegex, "$1") : "";
    }

    function valueFormatter(item) {
        console.log(item);
        if (!item?.school) {
            return "";
        }

        return (item.school[documentKey]) ?? "";
    }

    function onConfirm(item) {
        const targetElement = document.getElementById(targetElementId);

        if (targetElement) {
            targetElement.value = valueFormatter(item);
        }

        if (inputElement) {
            inputElement.value = itemFormatter(item);
        }
    }

    const numericRegex = /^\d+\\*\/*\d+$/; // match for all number or number[/or\]number format

    // debounce and/or cancel ongoing suggestions to prevent excessive requests
    let suggesting = false;
    const source = window.debounce(
        (query, populateResults) => {
            const trimmedQuery = query.trim();

            if (suggesting) {
                abortController.abort();
                abortController = new AbortController();
            }

            // the input may have been cleared/changed while this debounced call was pending
            if (trimmedQuery.length < 2 || inputElement.value.trim() !== trimmedQuery) {
                populateResults([]);
                return;
            }

            const targetElement = document.getElementById(targetElementId);

            if (numericRegex.test(trimmedQuery)) {
                if (targetElement) {
                    targetElement.value = inputElement.value;
                }
                populateResults([]);
                return;
            } else if (targetElement) {
                targetElement.value = "";
            }

            suggesting = true;
            handleSuggest(trimmedQuery)
                .then((results) => {
                    // discard responses for text that is no longer in the box
                    if (inputElement.value.trim() === trimmedQuery) {
                        populateResults(results);
                    }
                })
                .catch((e) => {
                    if (e.name !== "AbortError") {
                        throw e;
                    }
                })
                .finally(() => {
                    suggesting = false;
                });
        },
        300
    );

    const inputElement = document.getElementById(inputElementId);
    if (inputElement) {
        // create a placeholder element to render the autocomplete within
        const autoCompleteElement = document.createElement("div");
        const id = `__${inputElementId}`;
        inputElement.parentNode?.insertBefore(autoCompleteElement, inputElement);

        // create a hidden element to store the selected item ID
        const targetElement = document.createElement("input");
        targetElement.id = targetElementId;
        targetElement.name = targetElementId;
        targetElement.type = "hidden";
        inputElement.parentNode?.insertBefore(targetElement, inputElement);

        accessibleAutocomplete({
            element: autoCompleteElement,
            id,
            name: id,
            defaultValue: inputElement.value ?? "",
            autoselect: false,
            displayMenu: "overlay",
            minLength: 2,
            showAllValues: false,
            showNoOptionsFound: false,
            confirmOnBlur: false,
            source,
            templates,
            onConfirm,
            inputClasses: "govuk-input-autocomplete",
        });

        // axe-core's label-visibility check doesn't reliably resolve the <label for>
        // relationship once accessible-autocomplete swaps in this generated input, so
        // set an explicit aria-label from the original label's text as a direct, unambiguous
        // accessible name.
        const labelElement = document.querySelector(`label[for="${id}"]`);
        const generatedInput = document.getElementById(id);
        if (labelElement && generatedInput) {
            generatedInput.setAttribute("aria-label", labelElement.textContent.trim());
        }

        // accessible-autocomplete builds its own aria-describedby on the generated input
        // (pointing only at its internal "assistiveHint" keyboard-usage text), discarding
        // the original input's link to our hint and validation-error text. Re-attach both
        // so screen reader users still hear them via the enhanced input.
        if (generatedInput) {
            const hintId = `${inputElementId}-hint`;
            const errorId = `${inputElementId}-error`;
            const describedBy = [generatedInput.getAttribute("aria-describedby"), hintId];
            if (document.getElementById(errorId)) {
                describedBy.push(errorId);
            }
            generatedInput.setAttribute("aria-describedby", describedBy.filter(Boolean).join(" "));
        }

        inputElement.type = "hidden";

        autoCompleteElement.addEventListener("keydown", (e) => {
            // submit form automatically on pressing the Enter Key, whether an item has been selected or not
            if (e.key === "Enter") {
                autoCompleteElement.closest("form")?.submit();
            }
        });

        autoCompleteElement.addEventListener("input", (e) => {
            // keep the original input in sync with autocomplete input
            const target = e.target;
            let value = target.value?.toString();
            if (value === "0") {
                value = target.innerText;
            }

            inputElement.value = value;

            // cancel any in-flight suggestion request once the text is too short
            if ((value ?? "").trim().length < 2) {
                abortController.abort();
                abortController = new AbortController();
            }

            // clear any previously selected school
            if (e.key !== "Enter") {
                targetElement.value = "";
            }
        });
    }
}
