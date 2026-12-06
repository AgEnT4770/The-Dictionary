module UiEvents

open System.IO
open System.Windows.Forms
open Domain
open DictionaryOps
open SearchEngine
open Storage
open UiControls

let buildForm () : Form =
    let state = ref (Map.empty: Dict)
    let ui = createUi ()

    let refresh () =
        ui.LstWords.Items.Clear()
        state.Value
        |> search ui.TxtSearch.Text
        |> List.iter (fun (w, _) -> ui.LstWords.Items.Add w |> ignore)
        ui.LblStatus.Text <- sprintf "Words: %d (shown: %d)" state.Value.Count ui.LstWords.Items.Count

    let apply (result: Result<Dict, string>) =
        match result with
        | Ok newDict ->
            state.Value <- newDict
            refresh ()
        | Error msg -> MessageBox.Show msg |> ignore

    ui.BtnAdd.Click.Add(fun _ -> state.Value |> addWord ui.TxtWord.Text ui.TxtDef.Text |> apply)
    ui.BtnUpdate.Click.Add(fun _ -> state.Value |> updateWord ui.TxtWord.Text ui.TxtDef.Text |> apply)

    ui.BtnDelete.Click.Add(fun _ ->
        state.Value |> deleteWord ui.TxtWord.Text |> apply
        ui.TxtWord.Clear()
        ui.TxtDef.Clear())

    ui.TxtSearch.TextChanged.Add(fun _ -> refresh ())

    ui.LstWords.SelectedIndexChanged.Add(fun _ ->
        match ui.LstWords.SelectedItem with
        | null -> ()
        | item ->
            let w = string item
            ui.TxtWord.Text <- w
            ui.TxtDef.Text <- state.Value.[w])

    ui.BtnSave.Click.Add(fun _ ->
        saveToFile filePath state.Value
        MessageBox.Show("Saved to: " + filePath) |> ignore)

    ui.BtnLoad.Click.Add(fun _ ->
        match File.Exists filePath with
        | true ->
            state.Value <- loadFromFile filePath
            refresh ()
        | false -> MessageBox.Show "No saved file found." |> ignore)

    if File.Exists filePath then
        state.Value <- loadFromFile filePath

    refresh ()

    ui.Form