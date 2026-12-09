module Checkout

open Catalog
open CartOperations

let calculateTotal (cart: ShoppingCart) : decimal =
    cart
    |> List.choose findProductByName
    |> List.sumBy (fun p -> p.Price)

let buildReceipt (cart: ShoppingCart) : string =
    if List.isEmpty cart then
        "Your cart is empty!"
    else
        let lines =
            cart
            |> List.rev
            |> List.mapi (fun i name ->
                match findProductByName name with
                | Some p -> sprintf "%d. %s - %.2f EGP" (i + 1) p.Name p.Price
                | None -> sprintf "%d. %s" (i + 1) name
            )
        let total = calculateTotal cart
        let body = String.concat "\n" lines
        sprintf "=== FuncStore Receipt ===\n\n%s\n\n-------------------------\nTOTAL: %.2f EGP\n\nThank you for shopping!" body total