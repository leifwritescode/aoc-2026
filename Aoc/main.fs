let verses = [
    "a partridge in a pear tree"
    "two turtle doves"
    "three french hens"
    "four calling birds"
    "five gold rings"
    "six geese a laying"
    "seven swans a swimming"
    "eight maids a milking"
    "nine ladies dancing"
    "ten lords a leaping"
    "eleven pipers piping"
    "twelve drummers drumming"
]

let dates = [
    "first"
    "second"
    "third"
    "fourth"
    "fifth"
    "sixth"
    "seventh"
    "eighth"
    "ninth"
    "tenth"
    "eleventh"
    "twelfth"
]

let sing day =
    let selected = verses[0..day-1]
    let nth = dates[day-1]
    let concatenated =
        match selected with
        | [] -> ""
        | [last] -> last
        | first :: rest -> $"""{String.concat ", " (Seq.rev rest)}, and {first}"""
    printfn $"On the {nth} day of Christmas, my true love gave to me, {concatenated}."

let stepOnTheGas day =
    match day with
    | 1 -> aoc_2026_day1.main
    | 2 -> aoc_2026_day2.main
    | 3 -> aoc_2026_day3.main
    | 4 -> aoc_2026_day4.main
    | 5 -> aoc_2026_day5.main
    | 6 -> aoc_2026_day6.main
    | 7 -> aoc_2026_day7.main
    | 8 -> aoc_2026_day8.main
    | n when n > 0 && n <= 12 -> sing day
    | _  -> printfn "<integer> must be between 1 and 12 inclusive"

[<EntryPoint>]
let main argv =
    match argv with
    | [| day |] ->
        int day |> stepOnTheGas
        0
    | _ ->
        printfn "Usage: dotnet run <integer>"
        1
