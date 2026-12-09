# ADR-0015: Search answers the product listing from an OpenSearch index
Status: Accepted (between Seminar 8 and 9)
## Context
The product search matched the text with `ILIKE '%…%'` over the name and
the description. "mleta" did not find "mletá", one wrong letter found
nothing, and customers asked to filter by origin, price and stock and to
see how many products each filter leaves. PostgreSQL could do each part:
full-text search, `unaccent`, trigrams for typos, `GROUP BY` for the
counts. Putting them together, with ranking by relevance, is a search
engine we would write ourselves. The listing also asked the warehouse for
the stock of every page.

Decision drivers, in priority order:
1. Relevance: accents, typos and the name counting most, in one query.
2. Filters with counts that follow the text searched.
3. No second source of truth for products or stock.
## Decision
A new Search module keeps a products index in OpenSearch (Apache 2.0) and
answers the product listing itself (`GET /search/products`). It owns no
data: Catalog publishes the whole product with a version after every change
(`ProductChangedIntegrationEvent`), Warehouse the available stock with the
version of the product's stream after every movement
(`StockLevelChangedIntegrationEvent`). Both go into one document, and each
part takes only a higher version of its own, so a late message does not
overwrite a newer one and neither owner overwrites the other's part. An
index without products or stock asks the owner to send everything again.
The product detail and every decision stay with Catalog, Warehouse and
Ordering. Search stays a module of the one deployable (ADR-0001): the load
is on OpenSearch, which runs on its own anyway.
## Consequences
+ Accents, typos, relevance and filter counts come with the engine.
+ The listing is one query, without Catalog's database or the warehouse.
+ The index can be thrown away and rebuilt from Catalog and Warehouse.
− The listing is behind its owners by up to a second; the stock it shows is
  eventually consistent, the reservation stays the authority.
− One more thing to run: OpenSearch wants about half a gigabyte of memory.
− Every slice that changes a product and every movement of stock must
  publish the new state.
− When OpenSearch is down, the product listing is down.
