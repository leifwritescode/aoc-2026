module aoc_2026_day5

open System
open System.IO
open aoc_utils

type private Button =
    | SetOrAdd of b : int
    | Multiply of b : int
    | Divide of b : int
    | Replace of b : string * c : string
    | Octal
    | Backspace

let private parse fileName =
    File.ReadLines fileName
    |> Seq.fold (+) ""
    |> _.Split(" ")
    |> Seq.map (fun x ->
        let y = x[1..x.Length-2]
        let y0 = y[0]
        match y with
        | _ when y0 = 'o' -> Octal
        | _ when y0 = 'b' -> Backspace
        | _ when y0 = '*' -> Multiply (int y[1..])
        | _ when y0 = '/' -> Divide (int y[1..])
        | _ when y.Contains "->" ->
            let z = y.Split("->")
            Replace(z[0], z[1])
        | _ -> SetOrAdd (int y))

let private pushTheButton a button =
    let next =
        match button with
        | SetOrAdd(b = b) -> if a = 0 then b else (a * 10) + b
        | Multiply(b = b) -> if a = 0 then 0 else a * b
        | Divide(b = b) -> if a = 0 then 0 else a / b
        | Replace(b, c) -> string a |> _.Replace(b, c) |> int
        | Octal -> Convert.ToString(a, 8) |> int
        | Backspace -> if a = 0 then 0 else a / 10
    if next > 9999 then a else next

let private mutateState buttons state =
    buttons |> Seq.map (pushTheButton state)

let rec private findStates2 (k: int) (buttons: Button seq) (state: int Set) (frontier: int Set) =
    let reachable = frontier |> Seq.collect (mutateState buttons) |> set
    if reachable = frontier then state else
    let frontier = state |> Set.difference reachable
    let state = state |> Set.union reachable
    frontier |> findStates (k - 1) buttons state

and private findStates (k: int) (buttons: Button seq) (state: int Set) (frontier: int Set) =
    if frontier.IsEmpty || k = 0 then state
    else findStates2 k buttons state frontier

let private stepOnTheGas k input =
    findStates k input set[0] set[0]
    |> Seq.sum

let private part1 (input: Button seq) =
    findStates 3 input set[0] set[0]
    |> Seq.sum

let private part2 (input: Button seq) =
    findStates 10000 input set[0] set[0]
    |> Seq.sum

let main = 5 |> gasGasGas part1 part2 parse
