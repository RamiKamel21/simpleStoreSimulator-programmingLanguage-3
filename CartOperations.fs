module CartOperations

open System
open Catalog

//List of product names
type ShoppingCart = string list

let addToCart (productName: string) (cart: ShoppingCart) : ShoppingCart =
    match findProductByName productName with
    | Some product -> product.Name :: cart
    | None -> cart

let removeFromCart (productName: string) (cart: ShoppingCart) : ShoppingCart =
    let rec removeFirst acc (remaining: string list) =
        match remaining with
        | [] -> List.rev acc
        | head :: tail when String.Equals(head, productName.Trim(), StringComparison.OrdinalIgnoreCase) ->
            (List.rev acc) @ tail
        | head :: tail -> removeFirst (head :: acc) tail

    removeFirst [] cart
