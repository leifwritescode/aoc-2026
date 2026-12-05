module aoc_types

[<Struct>]
type Point2D<'T>(x: 'T, y: 'T) =
    member _.X = x
    member _.Y = y
    override _.ToString() = $"({x}, {y})"

type IntPoint2D = Point2D<int>

type Button =
    | SetOrAdd of b : int
    | Multiply of b : int
    | Divide of b : int
    | Replace of b : string * c : string
    | Octal
    | Backspace
