# ADR-0017: Synchronous calls to the warehouse are request/reply over the broker
Status: Accepted (Seminar 9)
## Context
The product detail asks for stock, and adding an item to an order
reserves it at once; both wait for the warehouse's answer. Which
way the question travels is a separate choice from what the shop does
without an answer (ADR-0016).

Decision driver: simplicity, one way of talking to the warehouse.

Considered: a REST API on the warehouse. The same dependency and the same
timeout; better for callers that do not share our messages.
## Decision
The calls stay `InvokeAsync` and go over RabbitMQ as request/reply with a
timeout of one second; the request expires with it.
## Consequences
+ No new API, no second client.
− The shop still depends on the warehouse synchronously.
− Every product detail goes through the broker and back.
