open System
open System.IO
open System.Reflection

let fail (message: string) =
    eprintfn $"{message}"
    exit 1

let parseDayNumber (args: string array) =
    match args with
    | [| argument |] ->
        match Int32.TryParse argument with
        | true, dayNumber -> dayNumber
        | false, _ -> fail $"Day number must be an integer, got '{argument}'"
    | _ -> fail "Day number not found, expected 'dotnet run <day>'"

let getDayModule dayNumber =
    match Assembly.GetExecutingAssembly().GetType($"Day{dayNumber}") with
    | null -> fail $"Module Day{dayNumber} not found"
    | dayModule -> dayModule

let getInput dayNumber =
    let path = Path.GetFullPath(Path.Combine(__SOURCE_DIRECTORY__, "..", "input", $"day{dayNumber}.txt"))
    if File.Exists path then File.ReadAllText path
    else fail $"Input file {path} not found"

let runPart (dayModule: Type) (input: string) (partNumber: int)=
    let result = dayModule.GetMethod($"part{partNumber}").Invoke(null, [| box input |])
    printfn $"part {partNumber}: {result}"

[<EntryPoint>]
let main args =
    let dayNumber = parseDayNumber args
    let dayModule = getDayModule dayNumber
    let input = getInput dayNumber
    runPart dayModule input 1
    runPart dayModule input 2
    0
