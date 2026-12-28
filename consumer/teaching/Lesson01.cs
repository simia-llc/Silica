var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
int calls = 0;
Func<string> operation = () => { calls++; return "data"; };
WriteLine($"{operation()}, calls={calls}; this invocation is a local delegate call");
oTranscript = transcript.ToString().TrimEnd();
oSuccess = true;
