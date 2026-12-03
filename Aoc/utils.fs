module aoc_utils

open System.Diagnostics

let withStopwatch label f args =
    let sw = Stopwatch.StartNew()
    let result = f args
    sw.Stop()
    printfn $"[{label}] elapsed: {sw.ElapsedMilliseconds}ms"
    result

let printResult label result =
    printfn $"\u001b[1;31m[{label}]\u001b[0m \u001b[1;32m%i{result}\u001b[0m"

let getStrings dayNum =
    ($"Data/input.day{dayNum}.txt",
     $"Day {dayNum}; Parse",
     $"Day {dayNum}; Part 1",
     $"Day {dayNum}; Part 2")

[<Struct>]
type Point2D<'T>(x: 'T, y: 'T) =
    member _.X = x
    member _.Y = y
    override _.ToString() = $"({x}, {y})"

type IntPoint2D = Point2D<int>
