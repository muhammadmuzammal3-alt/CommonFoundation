import React from "react";
import { Col, Container, Row } from "reactstrap";
import {
  allSharedComponents,
  TimestampToDateFormat,
} from "../../../../../shared";

const { MultiSelectTabComponent } = allSharedComponents;

const UptimePerDayTab = (props) => {
  const gridConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: false,
  };

  const multiSelectGridConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const tableHeaders = [
    {
      id: "date",
      Header: "date",
      accessor: "date",
      Cell: ({ value }) => (value ? TimestampToDateFormat(value) : ""),
    },
    {
      id: "expectedOperationTime",
      Header: "sp_uptime_basic_expected_operation_time",
      accessor: "expectedOperationTime",
    },
    {
      id: "actualOperationTime",
      Header: "sp_uptime_basic_actual_operation_time",
      accessor: "actualOperationTime",
    },
    {
      id: "uptime",
      Header: "sp_uptime_basic_uptime",
      accessor: "uptime",
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "",
    btnDelete: "",
    grid: "",
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="table react-table table-striped table-hover vertical__tabs__table">
            <MultiSelectTabComponent
              tableHeaders={[...tableHeaders]}
              gridConfiguration={gridConfiguration}
              multiSelectGridConfiguration={multiSelectGridConfiguration}
              headerTitle=""
              elementPrivilegesKeys={elementPrivilegesKeys}
              toastMessage=""
              gridData={[...props.uptimePerDay]}
              gridAllData={[]}
              setGridData={[]}
              removeAddButton={true}
            />
          </div>
        </Col>
      </Row>
    </Container>
  );
};

export default UptimePerDayTab;
