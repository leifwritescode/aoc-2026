module aoc_types

open System.Numerics

[<Struct>]
type Point2D<'T when 'T :> INumber<'T>>(x: 'T, y: 'T) =
    member _.X = x
    member _.Y = y
    override _.ToString() = $"({x}, {y})"
    static member (+) (a: Point2D<'T>, b: Point2D<'T>) = Point2D<'T>(a.X + b.X, a.Y + b.Y)
    static member (+) (a: Point2D<'T>, b: 'T) = Point2D<'T>(a.X + b, a.Y + b)
    static member (-) (a: Point2D<'T>, b: Point2D<'T>) = Point2D<'T>(a.X - b.X, a.Y - b.Y)
    static member (-) (a: Point2D<'T>, b: 'T) = Point2D<'T>(a.X - b, a.Y - b)
    static member (/) (a: Point2D<'T>, b: Point2D<'T>) = Point2D<'T>(a.X / b.X, a.Y / b.Y)
    static member (/) (a: Point2D<'T>, b: 'T) = Point2D<'T>(a.X / b, a.Y / b)
    static member (*) (a: Point2D<'T>, b: Point2D<'T>) = Point2D<'T>(a.X * b.X, a.Y * b.Y)
    static member (*) (a: Point2D<'T>, b: 'T) = Point2D<'T>(a.X * b, a.Y * b)

type IntPoint2D = Point2D<int>

type Button =
    | SetOrAdd of b : int
    | Multiply of b : int
    | Divide of b : int
    | Replace of b : string * c : string
    | Octal
    | Backspace

type MapInstr =
    | At of a : string * x : int * y : int // e.g. A is at 123,123
    | Between of a : string * b : string * c : string // e.g. A is between B and C
    | From of a : string * x : int * y : int * b : string // e.g. A is 123,123 from B
