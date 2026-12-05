module aoc_utils

open System.Diagnostics

let private benched label f =
    let start = Stopwatch.GetTimestamp()
    let result = f()
    let elapsed = Stopwatch.GetElapsedTime(start)
    printfn $"\u001b[34m[{label}] elapsed: {elapsed.TotalMilliseconds}ms\u001b[0m"
    result

let private result label value =
    printfn $"\u001b[1;91m[{label}]\u001b[0m \u001b[1;92m{value}\u001b[0m"

let private getInput day f =
    (fun () ->
    $"Data/input.day{day}.txt"
    |> f)
    |> benched $"Day {day}, Parse"

let gasGasGas part1 part2 parse day =
    let titlePart1 = $"Day {day}, Part 1"
    let titlePart2 = $"Day {day}, Part 2"
    let input = parse |> getInput day
    (fun () ->
    input
    |> part1)
    |> benched titlePart1
    |> result titlePart1
    (fun () ->
    input
    |> part2)
    |> benched titlePart2
    |> result titlePart2

let intermediate value =
    printfn $"\u001b[0;33m{value}\u001b[0m"
