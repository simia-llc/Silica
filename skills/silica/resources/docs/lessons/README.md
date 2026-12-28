# Learn the technique: course setup

This course explains how ordinary C# delegates become reusable behavior with private state. You need to know variables, methods and basic try/catch. You do not need prior experience with closures, tuple contracts or Silica.

The lessons run locally without Epicor Kinetic software. If your immediate goal is to call the installed library, start with [the native first-call walkthrough](../../../references/FIRST-CALL.md) instead. You can return to the course when you want to understand how the technique works.

## Run these examples in the native host

The [native course guide](EPICOR.md) contains every supplied Kinetic Function body and its setup. The course includes eleven lessons, eleven solutions, a failed-read variant, and a skill exercise. The console examples below remain the local learning route.

## Set up once

Use an installed .NET 8 or later SDK. Open a terminal in a folder where you keep learning projects and run:

```text
dotnet new console --name SilicaLessons
cd SilicaLessons
```

Keep the default implicit-usings and nullable settings. Create these three files in the same project folder. Copy the complete C# code from each linked listing, without Markdown fences or the surrounding explanation:

| File to create | Content to copy | Why it is here |
|---|---|---|
| Program.cs | [Lesson runner](../../examples/Lessons/Program.cs) | Replaces the generated Hello World program and selects L01 through L11. |
| Capabilities.cs | [Local composition implementation](../../src/Capabilities.cs) | Supplies the real document, bounded-I/O and traversal behavior used by the lessons. |
| Index.cs | [Reusable index example](../../../assets/Index.cs) | Supplies the different API used in the final lesson. |

All three listings are included in the package. The local course requires no Kinetic connection. Keep the supplied namespaces. The local teaching namespace is not the native library identifier.

## Check the setup

Run:

```text
dotnet run -- L01
```

Expect the heading L01 followed by `data, calls=1; this invocation is a local delegate call`. If you still see Hello World, Program.cs was not replaced. If Documents or IndexFactory is missing, check the project folder. The other two .cs files must be separate source files.

Run one lesson at a time while reading. `dotnet run -- all` is a convenient final check, not a substitute for following the explanations. Make exercise changes only in this learning project.

## Follow the lessons in order

| Lesson | What you will learn |
|---|---|
| [L01. A method you can pass around](L01.md) | Define a delegate, invoke it and distinguish it from a Function dispatch. |
| [L02. Choose the operation](L02.md) | Separate direct native behavior from bounded compositions and resource ownership. |
| [L03. Supply read and write behavior](L03.md) | Inject a dependency and observe failed-load state. |
| [L04. Create configured behavior](L04.md) | Understand factories, captured variables and independent instances. |
| [L05. Aliases and shared storage](L05.md) | Predict which edits are shared and which require saving. |
| [L06. Acquire a group](L06.md) | Trace framework acquisition and check the single current contract. |
| [L07. Exact types](L07.md) | Cast a boxed tuple correctly and understand a rejected shape. |
| [L08. Failed saves](L08.md) | Preserve pending edits and count real dependency calls. |
| [L09. Bounds and cleanup](L09.md) | Follow limits, ownership and failure reporting. |
| [L10. Complete the workflow](L10.md) | Compose load, edit, save and reconstruction. |
| [L11. Build another library](L11.md) | Transfer the method to an index with a fallible dependency. |

Each page includes the code being discussed. Try the exercise before opening its separate worked solution. When you are ready to use real storage, continue with [the native file walkthrough](../../../references/FILES.md).

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.
