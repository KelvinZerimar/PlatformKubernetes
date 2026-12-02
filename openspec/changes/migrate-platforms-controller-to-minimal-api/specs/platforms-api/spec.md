# Spec Delta

## Purpose

Expone las operaciones HTTP de plataformas para consultar la colección, consultar una plataforma individual y crear una nueva, manteniendo el contrato declarado por el controlador existente.

## ADDED Requirements

### Requirement: Listar plataformas
La API SHALL responder a `GET /Api/Platforms` con la colección de plataformas serializada como JSON.

#### Scenario: Listado exitoso
- **GIVEN** existen cero o más plataformas
- **WHEN** un cliente solicita `GET /Api/Platforms`
- **THEN** la API responde `200 OK` con la colección, incluso si está vacía

### Requirement: Consultar una plataforma por id
La API SHALL devolver la plataforma solicitada o `404 Not Found` cuando no exista.

#### Scenario: Plataforma encontrada
- **GIVEN** existe una plataforma con el id solicitado
- **WHEN** un cliente solicita `GET /Api/Platforms/{id}`
- **THEN** la API responde `200 OK` con esa plataforma como JSON

#### Scenario: Plataforma inexistente
- **GIVEN** no existe una plataforma con el id solicitado
- **WHEN** un cliente solicita `GET /Api/Platforms/{id}`
- **THEN** la API responde `404 Not Found`

### Requirement: Crear una plataforma
La API SHALL aceptar un cuerpo JSON válido, guardar la plataforma y responder con el recurso creado y su ubicación consultable, sin depender de un cliente de comandos.

#### Scenario: Creación exitosa
- **GIVEN** el cliente envía `name`, `Publisher` y `Cost`
- **WHEN** solicita `POST /Api/Platforms`
- **THEN** la API guarda la plataforma y responde `201 Created` con el recurso y una cabecera `Location` que apunta a `GET /Api/Platforms/{id}`
- **AND** no intenta enviarla a un servicio de comandos

#### Scenario: Cuerpo inválido o incompleto
- **GIVEN** el cuerpo está mal formado o no incluye un miembro requerido
- **WHEN** el cliente solicita `POST /Api/Platforms`
- **THEN** la API responde `400 Bad Request` y no crea una plataforma
