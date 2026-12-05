module aoc_2026_day5

open System.IO
open aoc_utils

let private parse fileName =
    File.ReadAllLines fileName

// our program is a collection of buttons
// we must find all possible numbers that can be reached by pressing an arbitrary combination of 3 buttons, including
// duplicates (e.g. pressing 9 three times is valid)
// we can likely memoise on the contents of the screen -> operation = new value
// and also 0 -> all operations so far = new value
// i have a feeling we'll need that in part 2...
let private part1 input = 0
let private part2 input = 0

let main = 5 |> gasGasGas part1 part2 parse
