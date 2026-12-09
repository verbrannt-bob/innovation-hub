import fotoPerfilDefecto from '../../assets/fotoPerfilDefecto.jpg'

function TarjetaUsuario(usuario) {
    if (!usuario) return null

    nombreCompleto = usuario.nombre + " " + usuario.apellido1 + (usuario.apellido2 ? " " + usuario.apellido2 : "")

    return (
        <div className="card" style="width: 18rem;">
            <img src={fotoPerfilDefecto} className="card-img-top" alt="..." />
            <div className="card-body">
                <h5 className="card-title">{nombreCompleto}</h5>
                <div>
                    <p className="etiqueta">Carrera </p>
                    <p className='card-text'>{usuario.carrera}</p>
                </div>
                <div>
                    <p className="etiqueta">Competencias </p>
                    {usuario.competencias?.slice(0, 3).map((competencia, index) => (
                        <p className='card-text' key={competencia._id || index}>
                            {competencia.nombre || competencia}
                        </p>
                    ))}
                </div>
                <div>
                    <p className="etiqueta">Disponibilidad </p>
                    <p className='card-text'>{usuario.disponibilidad}</p>
                </div>
            </div>
        </div>
    )
}

export default TarjetaUsuario