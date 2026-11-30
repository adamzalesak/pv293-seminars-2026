# ADR-0011: Wolverine replaces MediatR
Status: Accepted (Seminar 7)
## Context
After ADR-0010, events run on Wolverine while commands and queries still
run on MediatR: two dispatch tools, two pipelines (MediatR behaviors and
Wolverine middleware) and two mental models in one application.
Wolverine can also dispatch synchronously inside a request.

Decision drivers, in priority order:
1. One execution model for the whole application.
2. Consistency with ADR-0010.
## Decision
Wolverine replaces MediatR for commands and queries. The pipeline
behaviors (transaction, validation, audit, subscription ownership)
become Wolverine middleware. The team migrates all modules before the
next seminar.
## Consequences
+ One tool and one pipeline to learn and operate.
− A large one-off rewrite of every handler.
− Stronger coupling to a single framework.
− Loading aggregates and committing is done by the framework; it is
  visible only in the generated code.
