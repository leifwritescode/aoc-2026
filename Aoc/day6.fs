module aoc_2026_day6

open System.IO
open aoc_utils

let private parse fileName =
    File.ReadLines fileName
    |> Seq.fold (+) ""

let private part1 input = 0
let private part2 input = 0

let main = 6 |> gasGasGas part1 part2 parse
