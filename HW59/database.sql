create database postgres 
       with owner postgres; 
       
create table hw_59.gadgets
(
    id          serial
        constraint gadgets_pk
            primary key,
    name        varchar not null,
    description varchar
);

alter table hw_59.gadgets
    owner to postgres;