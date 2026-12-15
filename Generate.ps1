$source = @("using System.Collections.Generic;")
foreach ($line in Get-Content "$PSScriptRoot/Classes.md") {
    if ($line -match '^class (\w+) \{$') {
        $source += "", "public partial class $($Matches[1])", "{"
    } elseif ($line -match '^ \+([\w~]+) (\w+)$') {
        $type = $Matches[1].Replace('~Book~','<Book>').Replace('~Request~','<Request>')
        $source += "    public $type $($Matches[2]) { get; set; }"
    } elseif ($line -eq '}') {
        $source += "}"
    }
}
$source | Set-Content "$PSScriptRoot/Model.cs" -Encoding UTF8
