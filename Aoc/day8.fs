module aoc_2026_day8

open System
open aoc_utils

let private parseInput (_: string) =
    ("abcde", 60L, 8)

let inline private triangle k =
    k * (k + 1L) / 2L

let private findStep length p =
    let delta = p - length
    let discriminant = 1L + 8L * delta 
    let approx = sqrt (discriminant |> float) |> int64
    let root =
        if (approx + 1L) * (approx + 1L) <= discriminant then approx + 1L
        elif approx * approx > discriminant then approx - 1L
        else approx
    ((root - 1L) / 2L) + 1L

let private resolveCharAt target (str: string) =
    let l = str.Length |> int64
    let rec resolve p =
        if p < l then
            str.[int p]
        else
            let n = findStep l p
            let offset = p - (l + triangle (n - 1L))
            let prevIndex = (2L * n - 2L) - offset
            resolve prevIndex
    resolve target

let private findPassword start length str =
    seq {
        for i in 0 .. length - 1 do
            let index = start - 1L + (int64 i)
            str |> resolveCharAt index
    }
    |> Seq.toArray
    |> String

let private solvePart1 (input: string * int64 * int) =
    let str, pos, len = input
    str
    |> findPassword pos len

let private solvePart2 (input: string * int64 * int) =
    let str, pos, len = input
    let ohNoItsHugePos = 100000000000000L + pos
    str
    |> findPassword ohNoItsHugePos len

let main = 1 |> gasGasGas solvePart1 solvePart2 parseInput
