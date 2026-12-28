var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
int calls = 0;
Func<string> operation = () => { calls++; return "changed"; };
string first = operation();
string second = operation();
if (calls != 2 || first != "changed" || second != "changed") throw new Exception("Delegate call trace failed.");
WriteLine("changed, changed; calls=2");
oTranscript = transcript.ToString().TrimEnd();
oSuccess = true;
