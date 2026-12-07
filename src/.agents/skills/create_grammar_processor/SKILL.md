---
name: rightrule_build_grammar_processor
description: Create a grammar processor that does not rely on tokens to be delimited by spaces. The current implementation of tokenizer, parser, evaluator and interpreter recoginize a grammar that is described in grammar.txt. This skill should create a new way of processing statements where the elements of the statement do not have to be space delimited. The existing code should not be changed unless it is to simplify the injection of the new code. The new code needs to be able to be injected into RightRule, to replace the existing grammar processing classes
---

## 1. Scope & Rules
Do **NOT** make any code changes to existing RightRule classes

The new grammar processing code should be named based on the grammar processing technique chosen as the replacement.
The new grammar processing classes should be registered in the service collection.
The new grammar processing classes should be capable of being injected in to RightRule to replace the existing implementations of tokenizer, parser, evaluator and interpreter classes where necessary.
It should be possible to revert back to the original classes with minimal code change.

The grammar expects textual operators to be surrounded by spaces and symbolic operators can be adjacent to other statement elements or surrounded by spaces.

Update the grammar.txt file to represent the modification to the grammar rules.

Confirm the Syntax Checker works as expected with the new grammar rules.

## TESTS
Write new tests in XUnit that prove the new grammar processing classes work against the existing grammar and against the revised grammar that does not rely on elements of a statement to be space delimited

