module Day1

open System

let part1 (input: string) =
    input.Split('\n')
    |> Seq.countBy Int32.Parse
    |> Seq.sortByDescending snd
    |> Seq.take 3
    |> Seq.map fst
    |> Seq.reduce (*)

let part2 (input: string) =
    input.Split('\n')
    |> Seq.countBy Int32.Parse
    |> Seq.sortBy snd
    |> Seq.take 3
    |> Seq.map fst
    |> Seq.reduce (*)

