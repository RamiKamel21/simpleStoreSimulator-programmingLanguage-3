module StoreGUI

open System.Drawing
open System.Windows.Forms
open CartOperations
open Checkout

let run () =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let form =
        new Form(
            Text = "FuncStore - Simple Store Simulator",
            Size = Size(725, 450),
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedSingle,
            MaximizeBox = false
        )

    let catalogUI = CatalogPanel.create ()
    let cartUI = CartPanel.create ()
    let mutable currentCart: ShoppingCart = []

    cartUI.BtnAdd.Click.Add(fun _ ->
        match catalogUI.GetSelectedProductName() with
        | Some name ->
            currentCart <- addToCart name currentCart
            cartUI.Refresh currentCart
        | None ->
            MessageBox.Show("Please select a product from the catalog first.", "Notice")
            |> ignore)

    cartUI.BtnRemove.Click.Add(fun _ ->
        match cartUI.GetSelectedCartIndex() with
        | Some idx ->
            let orderedCart = List.rev currentCart
            let itemToRemove = orderedCart.[idx]
            currentCart <- removeFromCart itemToRemove currentCart
            cartUI.Refresh currentCart
        | None ->
            MessageBox.Show("Please select an item from your cart to remove.", "Notice")
            |> ignore)

    cartUI.BtnCheckout.Click.Add(fun _ ->
        let receipt = buildReceipt currentCart
        MessageBox.Show(receipt, "Checkout Summary") |> ignore

        if not (List.isEmpty currentCart) then
            currentCart <- []
            cartUI.Refresh currentCart)

    form.Controls.AddRange([| catalogUI.GroupBox; cartUI.GroupBox |])
    Application.Run(form)
