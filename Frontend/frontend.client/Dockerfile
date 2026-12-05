FROM node:lts-alpine
WORKDIR /usr/src/app
COPY package*.json ./
RUN npm install
COPY . .
RUN chown -R node:node /usr/src/app
EXPOSE 3000
USER node
CMD ["npm", "run", "dev", "--", "--host", "--port", "3000"]