module LogLevels

open System.Text.RegularExpressions

let exp = Regex @"\[(?<level>.*)\]:\s(?<message>.*)"

let mapLogLine (callback: Match -> string) (logLine: string) =
    let m = exp.Match(logLine)
    if m.Success then
        callback m
    else ""

let message: string -> string =
    let callback (m: Match) =
        let value = m.Groups["message"].Value
        value.Trim()
    mapLogLine callback

let logLevel: string -> string =
    let callback (m: Match) =
        let value = m.Groups["level"].Value
        value.ToLower()
    mapLogLine callback logLine

let reformat(logLine: string): string =
    sprintf "%s (%s)" (message logLine) (logLevel logLine)
