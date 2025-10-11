import sql from "mssql";
const dbConfig = {
    user: "sa",
    password: "$A1234",
    server: "172.26.220.202",
    database: "PESStorageInventory",
    options: {
        encrypt: false,
        trustServerCertificate: true,
    },
};
export default dbConfig;
// let pool: sql.ConnectionPool | null = null;
// export async function getDb(){
//     if (!pool){
//         pool = await sql.connect(dbConfig);
//     }
//     return pool;
// }
// Example database config (adjust as needed)
// const dbConfig = {
//   user: process.env.DB_USER,
//   password: process.env.DB_PASSWORD,
//   server: process.env.DB_SERVER,
//   database: process.env.DB_NAME,
//   options: {
//     encrypt: false, // for Azure
//     trustServerCertificate: true, // change to true for local dev
//   },
// };
// export default dbConfig;
//# sourceMappingURL=dbConfig.js.map