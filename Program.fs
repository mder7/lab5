open System

[<AbstractClass>]
type Figure() =
    abstract member Area : unit -> float
    override this.ToString() = sprintf "Фигура, площадь: %f" (this.Area())

type IPrint =
    abstract member Print : unit -> unit

type Rect(w:float, h:float) =
    inherit Figure()
    member val W = w with get, set
    member val H = h with get, set
    override this.Area() = this.W * this.H
    override this.ToString() =
        sprintf "Прямоугольник: ширина=%.2f, высота=%.2f, площадь=%.2f"
                this.W this.H (this.Area())
    interface IPrint with
        member this.Print() = printfn "%s" (this.ToString())

type Square(a:float) =
    inherit Rect(a, a)
    override this.ToString() =
        sprintf "Квадрат: сторона=%.2f, площадь=%.2f"
                this.W (this.Area())
    interface IPrint with
        member this.Print() = printfn "%s" (this.ToString())

type Circle(r:float) =
    inherit Figure()
    member val R = r with get, set
    override this.Area() = Math.PI * this.R * this.R
    override this.ToString() =
        sprintf "Круг: радиус=%.2f, площадь=%.2f"
                this.R (this.Area())
    interface IPrint with
        member this.Print() = printfn "%s" (this.ToString())

[<EntryPoint>]
let main argv =
    let arr : IPrint list =
        [ new Rect(5.0, 3.0) :> IPrint
          new Square(4.0) :> IPrint
          new Circle(2.5) :> IPrint ]

    for f in arr do
        f.Print()

    0
