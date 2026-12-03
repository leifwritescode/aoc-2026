module aoc_2026_day4

open System.IO
open aoc_utils

let private parseInput fileName =
    File.ReadAllLines(fileName)

let private solvePart1 input =
    0

let private solvePart2 input =
    0

let main = 
    let strFileName, strParse, strPart1, strPart2 = getStrings 3
    let input = withStopwatch strParse parseInput strFileName
    let partOneAns = withStopwatch strPart1 solvePart1 input
    printResult strPart1 partOneAns
    let partTwoAns = withStopwatch strPart2 solvePart2 input
    printResult strPart2 partTwoAns
