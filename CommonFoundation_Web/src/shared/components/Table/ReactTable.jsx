/* eslint-disable no-unused-vars */
import React, { useState } from "react";
import ReactTableBase from "./ReactTableBase";
import { connect } from "react-redux";
import { getItemFromStorage } from "../../../system";

const ReactTable = (props) => {
  const [pageSize, setPageSize] = useState(getItemFromStorage("pageSize"));

  const {
    items,
    headers,
    fetchData,
    total,
    pageCount,
    getData,
    screenConfiguration,
    setColumnPreferences,
    getCellProps,
    getTrProps,
    isUnixforUser,
  } = props;

  const tableConfig = {
    isEditable: false,
    isResizable: true,
    isSortable: true,
    serverSideSorting: screenConfiguration.serverSideSorting,
    withPagination: screenConfiguration.pagination,
    withSearchEngine: true,
    manualPageSize: [5, 10, 20, 50, 100, 200, 500, 1000],
    placeholder: "Search by First name...",
    fetchData,
    total,
    pageCount,
    getData,
    screenConfiguration,
    pageSize: pageSize ? pageSize : process.env.REACT_APP_PAGE_SIZE,
    isUnixforUser,
  };

  const defaultPropGetter = () => ({});

  return (
    <ReactTableBase
      data={items}
      key="searchable"
      columns={headers}
      tableConfig={tableConfig}
      setColumnPreferences={setColumnPreferences}
      getCellProps={getCellProps ? getCellProps : defaultPropGetter}
      getTrProps={getTrProps ? getTrProps : defaultPropGetter}
    />
  );
};

const mapStateToProps = (state) => ({
  isUnixforUser: state.authentication.isUnixforUser,
});

// mapping actions via props
export default connect(mapStateToProps)(ReactTable);
