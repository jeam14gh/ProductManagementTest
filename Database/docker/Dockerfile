FROM mcr.microsoft.com/mssql/server:2022-latest

USER root

COPY Database/docker/entrypoint.sh /usr/local/bin/product-db-entrypoint.sh
COPY Database/01_CreateDatabase.sql /docker-entrypoint-initdb.d/01_CreateDatabase.sql

RUN chmod +x /usr/local/bin/product-db-entrypoint.sh

ENTRYPOINT ["/usr/local/bin/product-db-entrypoint.sh"]
