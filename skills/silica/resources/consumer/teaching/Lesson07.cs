var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
Func<int> behavior = () => 7;
object boxed = (behavior, "1");
var exact = ((Func<int> Get, string Version))boxed;
var projection = new { Value = exact.Get(), exact.Version };
WriteLine(projection);
try
{
    var wrong = ((string Version, Func<int> Get))boxed;
}
catch (InvalidCastException)
{
    WriteLine("Reordered boxed tuple rejected.");
}
oTranscript = transcript.ToString().TrimEnd();
oSuccess = true;
