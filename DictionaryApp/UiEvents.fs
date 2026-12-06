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
    ui.Form