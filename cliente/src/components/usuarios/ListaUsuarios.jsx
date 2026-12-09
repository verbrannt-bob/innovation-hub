import TarjetaUsuario from './TarjetaUsuario.jsx'

function ListaUsuarios(usuarios, usuarioActivo) {
    if (!usuarios || usuarios.length === 0) {
        return (
            <div className="alert alert-info mb-0">
                Ningún usuario coincide con los filtros.
            </div>
        )
    }
    return (
        <div className="alert alert-info mb-0">
                Ningún usuario coincide con los filtros.
            </div>
    )
}

export default ListaUsuarios