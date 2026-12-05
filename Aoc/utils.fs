module aoc_utils

open System.Diagnostics

let withStopwatch label f args =
    let sw = Stopwatch.StartNew()
    let result = f args
    sw.Stop()
    printfn $"\u001b[34m[{label}] elapsed: {sw.ElapsedMilliseconds}ms\u001b[0m"
    result

let printResult label result =
    printfn $"\u001b[1;91m[{label}]\u001b[0m \u001b[1;92m%i{result}\u001b[0m"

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

let gasGasGas part1 part2 parse day =
    let titlePart1 = $"Day {day}, Part 1"
    let titlePart2 = $"Day {day}, Part 2"
    let input = $"Data/input.day{day}.txt" |> withStopwatch $"Day {day}, Parse" parse
    input |> withStopwatch titlePart1 part1 |> printResult titlePart1
    input |> withStopwatch titlePart2 part2 |> printResult titlePart2
