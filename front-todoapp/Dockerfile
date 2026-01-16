# Etapa 1: Construcción
FROM node:20-alpine as build
WORKDIR /app

# Copiamos dependencias primero para aprovechar caché
COPY package.json yarn.lock ./
RUN yarn install

# Copiamos el código y construimos
COPY . .
RUN yarn build

# Etapa 2: Servidor Producción
FROM nginx:alpine
# Copiamos los archivos estáticos generados por Vite (carpeta dist)
COPY --from=build /app/dist /usr/share/nginx/html
# Copiamos nuestra configuración de Nginx personalizada
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]