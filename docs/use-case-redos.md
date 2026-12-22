# Caso de uso: un regex que no se puede colgar

La "bomba ReDoS" clásica es un patrón inocente de aspecto: `(a+)+$` contra una
cadena de 64 `a` seguidas de una `b`. Un motor con backtracking prueba cada
forma de repartir esos `a` entre los dos grupos: el número de particiones crece
exponencialmente y el proceso se queda sin CPU. Es la razón por la que un
formulario que valida con un regex puede tumbar un servidor.

**b4n1-regex no retrocede.** Su motor es un Thompson NFA: avanza todas las
alternativas a la vez, así que el coste es *estados × longitud del texto*, nunca
exponencial. La misma bomba que cuelga a otros motores aquí responde en
**77 ms** (medido en la suite del proyecto).

## Instalar

```bash
pip install b4n1-regex
```

Hay paquete en PyPI, npm, NuGet, RubyGems, Packagist y Go (ver el README del
producto para los comandos de cada registro).

## Verlo

El repositorio del producto trae ejemplos ejecutables por lenguaje en
`examples/`. El caso es el mismo en todos: se compila el patrón una vez y se
consulta el texto; con la bomba, la respuesta llega en milisegundos.

> Dato publicado del motor: `No backtracking: a Thompson NFA advances every
> alternative together; cost is states × text length, never exponential.`
