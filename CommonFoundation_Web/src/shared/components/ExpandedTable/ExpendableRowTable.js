/* eslint-disable jsx-a11y/anchor-is-valid */
import React, { useEffect } from "react";
import { Table } from "reactstrap";
import { useTranslation } from "react-i18next";
import { useTable, useExpanded } from "react-table";

const ExpendableRowTable = (props) => {
  const { t } = useTranslation("common");

  const { columns, data } = props;

  const {
    toggleAllRowsExpanded,
    getTableProps,
    getTableBodyProps,
    headerGroups,
    rows,
    prepareRow,
  } = useTable(
    {
      columns,
      data,
    },
    useExpanded
  );

  useEffect(() => {
    toggleAllRowsExpanded(true);
    // eslint-disable-next-line
  }, []);

  return (
    <>
      <Table responsive {...getTableProps()}>
        <thead>
          {headerGroups.map((headerGroup) => (
            <tr {...headerGroup.getHeaderGroupProps()}>
              {headerGroup.headers.map((column) => {
                const { render, getHeaderProps } = column;
                return (
                  <th
                    className="border_bottom"
                    // getHeaderProps now receives a function
                    {...getHeaderProps()}
                  >
                    {typeof render("Header") === "string"
                      ? t(render("Header"))
                      : render("Header")}
                  </th>
                );
              })}
            </tr>
          ))}
        </thead>
        {rows.length > 0 ? (
          <tbody {...getTableBodyProps()}>
            {rows.map((row) => {
              prepareRow(row);
              return (
                <tr {...row.getRowProps()}>
                  {row.cells.map((cell) => (
                    <td {...cell.getCellProps()}>{cell.render("Cell")}</td>
                  ))}
                </tr>
              );
            })}
          </tbody>
        ) : (
          <tbody className="table table--bordered">
            <tr>
              <td className="text-center empty-table-row" colSpan="14">
                No Data Found!
              </td>
            </tr>
          </tbody>
        )}
      </Table>
    </>
  );
};

export default ExpendableRowTable;
