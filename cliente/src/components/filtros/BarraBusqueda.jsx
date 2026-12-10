function BarraBusqueda({ children, valor, onCambiar }) {
    return (

        <div className="card-body">
            <div className='row p-0 d-flex flex-column align-items-center mb-3 position-relative mx-3 g-3'>
                <form className="col-12 filtros-iniciativas p-0" role="search" onSubmit={(event) => event.preventDefault()}>
                    <input id="buscar" className="form-control me-2" type="search" placeholder="Buscar..."
                        aria-label="Buscar" value={valor} onChange={(event) => onCambiar(event.target.value)} />
                </form>
                <div className='col-12 d-flex justify-content-between p-0'>
                    {children}
                </div>
                
            </div>
        </div>
    )
}

export default BarraBusqueda