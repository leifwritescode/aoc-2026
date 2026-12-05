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

// for part 2, we're asking how many numbers we can reach if we use all of the buttons
// that's sum (r=1..k) = n^r possible permutations
// or, in human terms, 574304985 permutations
// or, in words, five hundred and seventy-four million three hundred and four thousand nine hundred and eighty-five
// actually doing those calculations is cheap, no big deal
// generating them, however, is very expensive
// so it's time for dynamic programming
// we understand intuitively that, given we start at zero
// - for a given sequence of buttons a given subsequence starting at the first will always result in the same value
// e.g, for the sequence [6] [bksp] [*8] ...
// - we know that 0 -> Set 6 -> Backspace -> Multiply 8 = 0 -> 6 -> 0 -> 0 = 0
// therefore we know that for a sequence such as [6] [bksp] [*8] [9]
// - we already know the answer to [6] [bksp] [*8]
// - therefore we only need to compute 0 -> [9] = 0 -> 9 = 9
// the question is how do we chunk this to afford the most improvement...
// if we only map from a known start to a known end, that's not very useful
// we could think about it in terms of state transitions, e.g. given a what does [6] [bksp] [*8] produce?
// we also know that there at most 10000 possible final values (0..9999)
// - we would only need to determine which of those is reachable, we don't care how, merely that it is
// if we iterated from 1..k (where k is number of buttons) and then inside that loop iterate from 0..9999
// we could maintain a set of values that have already been discovered (within the finite bound)
// and then for each value of k test each value of n to see if a button produces it, maintaining a set of values produced
// we can also track whether any button press altered the accumulator, as if no button does then no subsequent press will either
let private part2 (input: Button seq) =
    let mutable reached = seq { 0 } |> set
    let mutable frontier = seq { 0 } |> set
    while frontier |> Seq.length > 0 do
        let reachable =
            seq {
                for acc in frontier do
                    for b in input do
                        pushTheButton b acc
            }
            |> set
        frontier <- reached |> Set.difference reachable
        reached <- reachable |> Set.union reached
    reached |> Seq.sum

let main = 5 |> gasGasGas part1 part2 parse
