module UiControls

open System.Windows.Forms
open System.Drawing

type AppUi =
    { Form: Form
      TxtSearch: TextBox
      LstWords: ListBox
      TxtWord: TextBox
      TxtDef: TextBox
      BtnAdd: Button
      BtnUpdate: Button
      BtnDelete: Button
      BtnSave: Button
      BtnLoad: Button
      LblStatus: Label }

let createUi () : AppUi =
    let form = new Form(Text = "F# Dictionary", Size = Size(620, 520), StartPosition = FormStartPosition.CenterScreen)

    let label text x y =
        new Label(Text = text, Location = Point(x, y), AutoSize = true) :> Control

    let button text x y =
        new Button(Text = text, Location = Point(x, y), Size = Size(85, 30))

    let txtSearch = new TextBox(Location = Point(20, 30), Width = 250)
    let lstWords = new ListBox(Location = Point(20, 60), Size = Size(250, 330))
    let txtWord = new TextBox(Location = Point(300, 30), Width = 280)
    let txtDef = new TextBox(Location = Point(300, 90), Size = Size(280, 210), Multiline = true, ScrollBars = ScrollBars.Vertical)

    let btnAdd = button "Add" 300 315
    let btnUpdate = button "Update" 395 315
    let btnDelete = button "Delete" 490 315
    let btnSave = button "Save" 300 355
    let btnLoad = button "Load" 395 355
    let lblStatus = new Label(Location = Point(20, 410), AutoSize = true)

    let add (c: Control) = form.Controls.Add c

    add (label "Search:" 20 10)
    add (label "Word:" 300 10)
    add (label "Definition:" 300 70)
    add txtSearch
    add lstWords
    add txtWord
    add txtDef
    add btnAdd
    add btnUpdate
    add btnDelete
    add btnSave
    add btnLoad
    add lblStatus

    { Form = form
      TxtSearch = txtSearch
      LstWords = lstWords
      TxtWord = txtWord
      TxtDef = txtDef
      BtnAdd = btnAdd
      BtnUpdate = btnUpdate
      BtnDelete = btnDelete
      BtnSave = btnSave
      BtnLoad = btnLoad
      LblStatus = lblStatus }