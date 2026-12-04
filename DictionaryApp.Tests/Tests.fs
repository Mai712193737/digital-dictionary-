module DictionaryApp.Tests

open Xunit
open DictionaryApp

[<Fact>]
let ``addWord adds new word without modifying original dictionary`` () =
    let original = Domain.empty
    let res = Operations.addWord original "Algorithm" "A step-by-step procedure for solving a problem" "Noun"

    match res with
    | Ok updated ->
        Assert.Equal(0, Domain.count original)
        Assert.False(Domain.contains "Algorithm" original)
        Assert.Equal(1, Domain.count updated)
        match Domain.tryFind "algorithm" updated with
        | Some entry ->
            Assert.Equal("Algorithm", entry.Word)
            Assert.Equal("A step-by-step procedure for solving a problem", entry.Meaning)
            Assert.Equal("Noun", entry.PartOfSpeech)
        | None -> Assert.True(false)
    | Error _ -> Assert.True(false)

[<Fact>]
let ``addWord rejects duplicate words regardless of case`` () =
    let d1 =
        match Operations.addWord Domain.empty "Compiler" "Translates source code to machine code" "Noun" with
        | Ok d -> d
        | Error _ -> failwith "setup failed"

    match Operations.addWord d1 "  compiler  " "Another meaning" "Noun" with
    | Error [ WordAlreadyExists w ] -> Assert.Equal("compiler", w)
    | _ -> Assert.True(false)

[<Fact>]
let ``addWord rejects blank word or blank meaning`` () =
    match Operations.addWord Domain.empty "   " "Valid meaning" "Noun" with
    | Error errs -> Assert.Contains(WordRequired, errs)
    | Ok _ -> Assert.True(false)

    match Operations.addWord Domain.empty "Variable" "" "Noun" with
    | Error errs -> Assert.Contains(MeaningRequired, errs)
    | Ok _ -> Assert.True(false)

    match Operations.addWord Domain.empty "" "  " "Noun" with
    | Error errs ->
        Assert.Contains(WordRequired, errs)
        Assert.Contains(MeaningRequired, errs)
    | Ok _ -> Assert.True(false)

[<Fact>]
let ``updateWord modifies existing word and preserves original`` () =
    let d1 =
        match Operations.addWord Domain.empty "Recursion" "Old meaning" "Noun" with
        | Ok d -> d
        | Error _ -> failwith "setup failed"

    match Operations.updateWord d1 "Recursion" "A function that calls itself" with
    | Ok d2 ->
        Assert.Equal("Old meaning", (Domain.tryFind "Recursion" d1).Value.Meaning)
        Assert.Equal("A function that calls itself", (Domain.tryFind "Recursion" d2).Value.Meaning)
    | Error _ -> Assert.True(false)

[<Fact>]
let ``updateWord returns WordNotFound when word is missing`` () =
    match Operations.updateWord Domain.empty "Unknown" "Some meaning" with
    | Error [ WordNotFound w ] -> Assert.Equal("Unknown", w)
    | _ -> Assert.True(false)

[<Fact>]
let ``updateWord rejects blank word or blank meaning`` () =
    let d1 =
        match Operations.addWord Domain.empty "Database" "Organized collection of data" "Noun" with
        | Ok d -> d
        | Error _ -> failwith "setup failed"

    match Operations.updateWord d1 "Database" "   " with
    | Error errs -> Assert.Contains(MeaningRequired, errs)
    | Ok _ -> Assert.True(false)

    match Operations.updateWord d1 "" "Updated meaning" with
    | Error errs -> Assert.Contains(WordRequired, errs)
    | Ok _ -> Assert.True(false)