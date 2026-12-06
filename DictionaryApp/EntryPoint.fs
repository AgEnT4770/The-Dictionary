module EntryPoint

open System
open System.Windows.Forms
open UiEvents

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.Run(buildForm ())
    0