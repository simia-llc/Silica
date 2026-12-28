var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
Func<int> behavior = () => 7;
object boxed = (behavior, 1);
var exact = ((Func<int> Get, int Version))boxed;
bool rejected = false;
try
{
    var wrong = ((string Version, Func<int> Get))boxed;
}
catch (InvalidCastException)
{
    rejected = true;
}
if (!rejected || exact.Get() != 7 || exact.Version != 1) throw new Exception("Tuple check failed.");
WriteLine("Value=7, Version=1; wrong shape rejected");
oTranscript = transcript.ToString().TrimEnd();
oSuccess = true;
