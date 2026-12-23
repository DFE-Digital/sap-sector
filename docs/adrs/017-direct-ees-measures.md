# 017 — Direct EES access for Sector measures

**Status** Draft for [SIP1SECTOR-516](../analysis/003-ees-api-spike.md). [ADR 016](016-data-storage-strategy-updated.md) remains in force.

## Decision proposed

For EES-backed measures, replace reads from generated performance views with direct versioned EES requests through Sector repository interfaces. Keep one authoritative measure source per release. Do not switch to CSV or an older dataset on a failed request. Continue using the existing authoritative sources for establishment search, peer membership and similarity characteristics.

## Alternatives evaluated

The current PostgreSQL snapshot supports set-based comparisons and isolates page requests from upstream outages. Each release requires data preparation, mapping and view generation. Public's model moves that work toward versioned C# definitions, metadata checks and cached reads. It adds runtime dependence on EES availability, latency and request limits.

## Consequences

- Generate identifiers from approved metadata. Review identifier changes alongside property mappings. Resolve exact dataset versions before enabling a release.
- Resolve school membership through Sector first. Batch location IDs per dataset and preserve multiple IDs per URN. Reject ambiguous matches. Distinguish missing measures from unavailable upstream responses.
- Cache by dataset, release, mapping revision, period, locations, filters and indicators. Invalidate withdrawn versions immediately. Keep embargoed and public entries separate. Avoid simultaneous duplicate requests.
- Expose unavailable results explicitly when a complete comparison cannot be produced. Never compute a peer average from an incomplete API page.

## Approval criteria

1. Match existing measures across three years, pupil filters, primary and secondary groups, LA and England benchmarks, destinations and comparison pages. Compare missing and suppressed values, peer averages and top performers.
2. Demonstrate acceptable cold and warm page latency, request volume and memory with realistic groups. Agree limits with EES. Verify 403 withdrawal, 429, timeout, cache expiry and release activation.
3. Agree shared client ownership and release support with Public. Confirm rollback to the prior service deployment is safe for the approved data versions. Obtain engineering, data owner and architecture review.

The [local test](../analysis/evidence/ees-516/poc/direct.json) covers one secondary group and two Attainment 8 selections. It supports further evaluation. No production migration is approved.
