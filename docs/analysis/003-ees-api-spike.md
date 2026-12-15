# SIP1SECTOR-516 | Using EES for school measures

**Recommendation for review.** Use [Public’s API approach](https://github.com/DFE-Digital/sap-public/pull/774) for school measures once it passes whole-page testing. Keep the current service unchanged until then.

Today Sector downloads CSVs, builds PostgreSQL views and reads measures from them. Public queries EES directly and caches results. We tested Public’s client behind Sector’s existing KS4 repository interface. Sector still decides which schools are similar and calculates their averages.

## What worked

- **School comparisons.** For Attainment 8, we tested one school, a pair and a group of 51. All 100 available values matched the CSV. Both sources lacked two values for one school. Peer averages matched at 48.7 for all pupils and 46.9 for boys.
- **Full load.** EES reported 137,975 rows. We retrieved 28 pages with 137,975 unique keys. Sector loaded the same version’s CSV into local PostgreSQL and counted 137,975 rows.

## How to retrieve the data

| Source or task | Use |
|---|---|
| School, local authority and England measures | POST for the required periods and filters. Request the group together. |
| Complete releases and bulk checks | Versioned CSV. The schools query transferred 3.6 times as much compressed data. |
| Discovery and preview | GET publications, datasets, versions and metadata. Check a small sample before loading. |
| Destinations | Keep the existing supply until EES explains 265,080 extra district rows in the query. |
| Establishments, peer groups and custom data | Keep their existing sources. |

**Paging.** Start at page 1. Use 5,000 rows for wide datasets and 10,000 for narrow ones. Sort by period, geography, locations and filters. Check every page and compare unique keys with EES’s original total.

**Versions and manifest.** Keep DataSetId in `raw_sources.json`. Check for withdrawals and select the latest published release by date. Small pages repeated a version, so verify the full list before choosing. Pin the exact version, review metadata and changes, and reload corrected releases in full. Record candidate and approved versions separately in `versions.json`, with mapping revision, counts and validation status. Approve only after checks pass.

**Errors.** Stop serving a dataset on 403 and confirm withdrawal. Check the ID and version on 404. For batch timeouts, 408, 429 and temporary server errors including 504, retry up to three times after 1, 2 and 4 seconds. Respect Retry-After.

## What remains

Test three years of results, benchmarks, other measures and page speed. Sector and Public engineers need to review the [draft ADR](../adrs/017-direct-ees-measures.md). Ask EES to confirm paging, district counts and rate limits. Record decisions on [SIP1SECTOR-516](https://dfedigital.atlassian.net/browse/SIP1SECTOR-516).

[Run the proof of concept](evidence/ees-516/poc/README.md) · [Test evidence](evidence/ees-516.md)
