import React from "react";
import { Container, Row, Col } from "reactstrap";
import {
  allSharedComponents,
  UTCToDateTimeFormat,
} from "../../../../../shared";

const { MultiSelectTabComponent } = allSharedComponents;

const MessagesTab = (props) => {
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
      id: "downtimeCategory",
      Header: "sp_uptime_basic_downtime_category",
      accessor: "downtimeCategory",
    },
    {
      id: "globalMessageCode",
      Header: "sp_uptime_basic_global_message_code",
      accessor: "globalMessageCode",
    },
    {
      id: "globalMessageDescription",
      Header: "sp_uptime_basic_global_message_description",
      accessor: "globalMessageDescription",
    },
    {
      id: "timeOccurred",
      Header: "sp_uptime_basic_time_occurred",
      accessor: "timeOccurred",
      Cell: ({ value }) => (value ? UTCToDateTimeFormat(value) : ""),
    },
    {
      id: "downtimeStart",
      Header: "sp_uptime_basic_downtime_start",
      accessor: "downtimeStart",
      Cell: ({ value }) => {
        if (value) {
          let updatedValue = value.split("+");
          return UTCToDateTimeFormat(updatedValue[0]);
        } else return "";
      },
    },
    {
      id: "downtimeEnd",
      Header: "sp_uptime_basic_downtime_end",
      accessor: "downtimeEnd",
      Cell: ({ value }) => {
        if (value) {
          let updatedValue = value.split("+");
          return UTCToDateTimeFormat(updatedValue[0]);
        } else return "";
      },
    },
    {
      id: "duration",
      Header: "sp_uptime_basic_duration",
      accessor: "duration",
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
              gridData={[...props.messages]}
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

export default MessagesTab;
