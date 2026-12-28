# 1. Install Silica and make your first call

By the end of this page, an Epicor Kinetic Function will call Silica and return one ordinary Boolean. This first example only asks whether a file exists. It does not create, edit or delete anything.

## Before you begin

You need a Kinetic environment where you are authorized to import Function libraries and run a custom-code Function. Use an appropriate development environment for learning. Select `dist/targets/<target>/Silica.efxj` for your native package version. You do not need a separate DLL, Python or a Silica build tool.

The example uses the native host’s configured CompanyData folder. If that backend is not available to your account, an error from the storage operation is a configuration/access result. It is not a reason to remove the contract check.

## Step 1: import the library

In Kinetic Function Library Designer, use the supported EFXJ import operation to import Silica.efxj. If Silica already exists, export the current library before replacing it. After import, inspect the library and use the designer's validation/regeneration route.

Check these concrete results before continuing:

- Library name: Silica.
- Five public Functions: GetFramework, GetDocumentFactory, GetIOHelpers, GetLocationFactory and GetTraversal.
- The library is enabled, published for referenced calls, and mapped to your intended company.

These are the required settings. Menu placement can differ by Kinetic client/build. The [installation reference](../reference/INSTALLATION.md) describes target selection and update steps.

## Step 2: create a small calling Function

Use a separate Function library for your own code. Add a declared library reference to Silica. Create a custom-code Function named CheckSilica with this signature:

| Direction | Argument | Type |
|---|---|---|
| Output | oExists | System.Boolean |

There are no input arguments. Keep your calling library in an authorized development/staging setup and mapped to the same intended company. Paste the [complete CheckSilica body](../../consumer/guide/FirstCall.cs) into the Function's custom-code editor. That listing includes the small local acquisition helper at the bottom. The application code you work with is:

```csharp
var native = GetSilica();
var path = new Ice.Customization.Sandbox.FilePath(
    Ice.Customization.Sandbox.ServerFolder.CompanyData,
    "SilicaSample-readonly-example.txt");
oExists = native.File.Exists(path);
```

## Step 3: run it and read the result

Validate the calling Function, then execute it using your normal authorized Function test/run route. For an unpublished teaching library, use its staging route. You are executing CheckSilica, not trying to return the behavioral DataSet directly to a remote client.

| Output | What you should see |
|---|---|
| oExists | True if that exact file is visible; otherwise the native existence result, commonly False |

The filename is only a read-only example. Do not create it just to make the answer True. A False result can be a successful smoke run. If the call throws, use the checks below rather than treating an exception as False.

## What those lines actually do

`GetSilica()` calls Silica's native acquisition Function once, validates contract 2 and its payload, and returns named File and Directory capabilities. The helper is a C# local function included in the complete body above. It is not a method the Kinetic runtime automatically provides. Keep its maintained definition with your caller. Your application code never indexes a DataSet or repeats a tuple cast.

`FilePath` combines a configured Sandbox folder with a relative path. It is not a Windows drive path. The final line calls `Exists` on the acquired native capability and returns its Boolean result through your Function's scalar output.

## If it does not work

| Symptom | First thing to check |
|---|---|
| EfxLib.Silica does not compile | The caller's declared library reference and Silica's published/public state. |
| Your Function is unavailable | The calling library's enabled state, company mapping and chosen staging/published route. |
| Contract mismatch | You imported the current package and are using its matching code. Every acquisition expects 1. |
| Invalid carrier/capability | Use the matching complete helper and library from this package. Do not work around the validation. |
| Storage/access exception | CompanyData configuration, current account rights and the exact native failure. |

**Next:** [Build a document using memory as storage](DOCUMENT.md). That shows why returning behavior is useful before adding file I/O.

Compile and test this body in the receiving host. Local tests do not prove native runtime behavior.

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.
