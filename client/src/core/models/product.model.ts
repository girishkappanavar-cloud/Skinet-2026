// export interface Root {
//   pageIndex: number
//   pageSize: number
//   count: number
//   data: Product[]
// } // this was used for pagination 

export type Product= {
  name: string
  description: string
  price: number
  pictureUrl: string
  type: string
  brand: string
  quantityInStock: number
  id: number
}

// interfaces or types can be used to describe the shape of date that we are going to use