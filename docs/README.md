# Start here: Silica

Silica lets an Epicor Kinetic Function obtain reusable C# behavior and use it during the current request. You can work with Sandbox files directly, or compose those operations into a document with Load, SetText and Save behavior.

**Start with [Install Silica and make your first call](guide/FIRST-CALL.md).** The documentation is written in Markdown. Follow the walkthroughs below in order. Each links to the next step.

## I want to use Silica in the native host

Follow these pages in order. Each page tells you where the code runs, which Function arguments to create, what to paste and what to expect.

1. [Install Silica and make your first call](guide/FIRST-CALL.md). Read an existence result without creating a file.
2. [Build a document without touching disk](guide/DOCUMENT.md). Learn the returned factory, callbacks and state using memory as storage.
3. [Save and reopen a real document](guide/FILES.md). Use CompanyData, retain an exact cleanup address and verify persistence in a later request.

## I want to understand delegates, factories and closures

Start with the [course setup](lessons/README.md), then follow the eleven lessons. You need basic C#. Each new concept is explained before it is used. The course can run locally without Kinetic software. Each lesson includes the code under discussion, an expected result, an exercise and a separate worked answer. Every lesson and solution also has a [Kinetic Function version](lessons/EPICOR.md).

## I want an AI agent to work with Silica

Start the agent with the [Silica AI entry point](ai/README.md). The included [AI resources guide](reference/AI-RESOURCES.md) explains how to install the reusable silica skill and how it differs from the Silica-specific instructions.

## I need to look something up

| Question | Reference |
|---|---|
| Which typed helper and member do I use? | [Public contracts](reference/CONTRACTS.md) |
| Which native operation is available? | [Native API index](reference/API.md) |
| What does a term such as capability or carrier mean? | [Terms](reference/API.md#terms) |
| Who owns state, storage and streams? | [Architecture](reference/ARCHITECTURE.md) |
| What do I do when a call fails? | [Troubleshooting](reference/TROUBLESHOOTING.md) |
| Which target package and folder values are available? | [Compatibility](reference/COMPATIBILITY.md) |
| How do I recreate the optional teaching Functions? | [Kinetic Function versions](lessons/EPICOR.md) |

All five acquisitions use one current contract version, 1. The references describe the package targets and receiving-host checks.

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.
