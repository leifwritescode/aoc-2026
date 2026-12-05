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
    |> Seq.map (fun x -> x[1..x.Length-2])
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

let private pushTheButton next a =
    match next with
    | SetOrAdd(b = b) -> if a = 0 then a else (a * 10) + b
    | Multiply(b = b) -> if a = 0 then 0 else a * b
    | Divide(b = b) -> if a = 0 then 0 else a / b
    | Replace(b, c) -> string a |> _.Replace(b, c) |> int
    | Octal -> Convert.ToString(a, 8) |> int
    | Backspace -> if a = 0 then 0 else a >>> 1

let private pushAllTheButtons buttons =
    buttons
    |> Seq.fold (fun acc b -> acc |> pushTheButton b)

// our program is a collection of buttons
// we must find all possible numbers that can be reached by pressing an arbitrary combination of 3 buttons, including
// duplicates (e.g. pressing 9 three times is valid)
// we can likely memoise on the contents of the screen -> operation = new value
// and also 0 -> all operations so far = new value
// i have a feeling we'll need that in part 2...
let private part1 input = 0

let private part2 input = 0

let main = 5 |> gasGasGas part1 part2 parse
