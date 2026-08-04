/* eslint-disable no-unused-vars */
import React from "react";
import ReactTableBase from "./ReactTableBase";

const ExpandedReactTable = (props) => {
  const {
    items,
    headers,
    getData,
    screenConfiguration,
    getCellProps,
    getTrProps,
  } = props;

  const tableConfig = {
    getData,
    screenConfiguration,
  };

  const defaultPropGetter = () => ({});

  return (
    <ReactTableBase
      data={items}
      key="searchable"
      columns={headers}
      tableConfig={tableConfig}
      getCellProps={getCellProps ? getCellProps : defaultPropGetter}
      getTrProps={getTrProps ? getTrProps : defaultPropGetter}
    />
  );
};

// mapping actions via props
export default ExpandedReactTable;
