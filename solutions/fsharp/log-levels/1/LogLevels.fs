module LogLevels

let message (logLine: string): string =
    let tail = logLine.Split(":")[1]
    tail.Trim()

let logLevel(logLine: string): string =
    let head = logLine.Split(":")[0]
    head[1..(String.length head - 2)].ToLower()

let reformat(logLine: string): string =
    sprintf "%s (%s)" (message logLine) (logLevel logLine)
