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

    ui.Form