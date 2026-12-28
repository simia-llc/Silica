# Run the course examples in the native host

Each lesson includes a native Function body. Compile and test the selected examples in your receiving host.

## Set up one lesson

Use an authorized development Function library with a declared reference to published Silica. Create a custom-code Function and add these outputs, in order:

| Direction | Name | Type |
|---|---|---|
| Output | oTranscript | System.String |
| Output | oSuccess | System.Boolean |

There are no inputs. In the custom-code editor's using directives, include System, System.IO, System.Linq and System.Collections.Generic. Copy the entire linked Function body, including its local acquisition helpers. Map the caller to your intended company and use its appropriate staging/published invocation route. Success returns oSuccess = true and the lesson's printed observations in oTranscript. A failing assertion throws.

## Complete native bodies

These are complete Function bodies.

| Lesson | Native lesson body | Native worked solution |
|---|---|---|
| L01 | [Lesson 01](../../consumer/teaching/Lesson01.cs) | [Solution 01](../../consumer/teaching/Solution01.cs) |
| L02 | [Lesson 02](../../consumer/teaching/Lesson02.cs) | [Solution 02](../../consumer/teaching/Solution02.cs) |
| L03 | [Lesson 03](../../consumer/teaching/Lesson03.cs) | [Solution 03](../../consumer/teaching/Solution03.cs) |
| L04 | [Lesson 04](../../consumer/teaching/Lesson04.cs) | [Solution 04](../../consumer/teaching/Solution04.cs) |
| L05 | [Lesson 05](../../consumer/teaching/Lesson05.cs) | [Solution 05](../../consumer/teaching/Solution05.cs) |
| L06 | [Lesson 06](../../consumer/teaching/Lesson06.cs) | [Solution 06](../../consumer/teaching/Solution06.cs) |
| L07 | [Lesson 07](../../consumer/teaching/Lesson07.cs) | [Solution 07](../../consumer/teaching/Solution07.cs) |
| L08 | [Lesson 08](../../consumer/teaching/Lesson08.cs) | [Solution 08](../../consumer/teaching/Solution08.cs) |
| L09 | [Lesson 09](../../consumer/teaching/Lesson09.cs) | [Solution 09](../../consumer/teaching/Solution09.cs) |
| L10 | [Lesson 10](../../consumer/teaching/Lesson10.cs) | [Solution 10](../../consumer/teaching/Solution10.cs) |
| L11 | [Lesson 11](../../consumer/teaching/Lesson11.cs) | [Solution 11](../../consumer/teaching/Solution11.cs) |

The [L03 failed-read variant](../../consumer/teaching/Lesson03Failure.cs) uses the same output signature. The [skill exercise](../../consumer/teaching/SkillExercise.cs) also uses that signature and checks seven behaviors: aliases/isolation, failure preservation, guard release, reentry rejection/recovery, ordinal keys and missing keys.

## What changes from the console examples

The lesson's operations and assertions remain the same. Console.WriteLine appends to the returned transcript. Documents.Create and BoundedIO calls use the published Silica document factory and I/O helpers. The local teaching DocumentGroup is reconstructed as a typed tuple backed by Silica's real document factory. It is not a second Silica contract. The IndexFactory method body is embedded unchanged as a local factory. L03's command-line switch becomes a fixed Boolean in its separate failure Function. The optional Action nullable annotation is omitted for the native host. All five Silica acquisitions still use contract 2.

The console listings remain useful for the local course. These native listings are the exact host versions to paste into Epicor Kinetic software. Do not paste a console project's class declarations or command-line runner into a Function body.

## Check the results

Run each lesson and compare its transcript with the expected result.
Local tests do not establish native access or storage permissions.

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.
