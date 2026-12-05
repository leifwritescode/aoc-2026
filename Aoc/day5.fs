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
    |> Seq.fold (+) "" // it's just the one line so fold for the sake of reducing it
    |> _.Split(" ") // separated by spaces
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
        | _ -> SetOrAdd (int y)
        )

let private pushTheButton button a =
    let next =
        match button with
        | SetOrAdd(b = b) -> if a = 0 then b else (a * 10) + b
        | Multiply(b = b) -> if a = 0 then 0 else a * b
        | Divide(b = b) -> if a = 0 then 0 else a / b
        | Replace(b, c) -> string a |> _.Replace(b, c) |> int
        | Octal -> Convert.ToString(a, 8) |> int
        | Backspace -> if a = 0 then 0 else a / 10
    if next > 9999 then a else next

let private pushAllTheButtons (buttons: Button seq) =
    buttons
    |> Seq.fold (fun acc b -> acc |> pushTheButton b) 0

[<TailCall>]
let private permutations (buttons: Button seq) =
    seq {
        for a in buttons do
            yield seq { a }
            for b in buttons do
                yield seq { a; b }
                for c in buttons do
                    yield seq { a; b; c }
    }

let private part1 (input: Button seq) =
    input
    |> permutations
    |> Seq.map pushAllTheButtons
    |> set
    |> Seq.sum

let private part2 (input: Button seq) = 0

let main = 5 |> gasGasGas part1 part2 parse
