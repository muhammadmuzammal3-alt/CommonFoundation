import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import classNames from "classnames";
import { Button, Modal, ModalBody } from "reactstrap";
import Draggable from "react-draggable";
import { machineActions } from "../../../redux/actions";
import ReactTableWithoutPagination from "../table/ReactTableWithoutPagination";
import { filterTypesConstant } from "../../constants";

import {
  useWindowSize,
  getDraggableBounds,
} from "../CustomHookForDraggable/useWindowSize";

let dragFlag = true;
const MachineBulkUpdateModal = (props) => {
  const { t } = useTranslation("common");
  const WorkingSchedulesHeader = [
    {
      Header: t("name"),
      accessor: "name",
      type: filterTypesConstant.TEXT,
    },
    {
      Header: t("code"),
      accessor: "code",
      type: filterTypesConstant.TEXT,
    },
    {
      Header: t("organization"),
      accessor: "organization.name",
      type: filterTypesConstant.TEXT,
    },
  ];
  const HolidayProfilesHeaders = [
    {
      Header: t("name"),
      accessor: "name",
      type: filterTypesConstant.TEXT,
    },
    {
      Header: t("description"),
      accessor: "description",
      type: filterTypesConstant.TEXT,
    },
    {
      Header: t("organization"),
      accessor: "organization.name",
      type: filterTypesConstant.TEXT,
    },
  ];
  const [selectedRowId, setselectedRow] = useState({ id: 0, value: false });
  const [header, setHeader] = useState([]);
  const [data, setData] = useState([]);
  const [wWidth, wHeight] = useWindowSize();
  const [draggableBounds, setDraggableBounds] = useState({});
  const [dragPosition, setDragPosition] = useState({ x: 0, y: 0 });
  const modalClass = classNames({
    "modal-dialog--colored": false,
    "modal-dialog--header": true,
  });
  const tableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: false,
  };
  useEffect(() => {
    dragFlag = true;
  }, [wWidth, wHeight]);
  useEffect(() => {
    if (props.machineModalContent === "holiday_profiles") {
      setHeader(HolidayProfilesHeaders);
      setData(props.allHolidayProfiles);
    } else {
      setHeader(WorkingSchedulesHeader);
      setData(props.allWorkingSchedules);
    }
    // eslint-disable-next-line
  }, [props.machineModalContent]);
  const submitHandler = () => {
    let ids = [];
    const SelectedRows = [...props.SelectedRows];
    if (SelectedRows.length > 0) {
      SelectedRows.forEach((row) => {
        ids = [...ids, row.id];
      });
    }
    let object = {};
    if (props.machineModalContent === "holiday_profiles") {
      object = {
        holidayProfileId: selectedRowId.id.id,
        machineIds: ids,
      };
    } else {
      object = {
        workingScheduleId: selectedRowId.id.id,
        machineIds: ids,
      };
    }
    props.machineBulkUpdate(object, props.gridState);
    props.machineModalToggle();
  };
  const setBounds = () => {
    setDraggableBounds(getDraggableBounds(".toolbar"));
    dragFlag = false;
  };
  return (
    <React.Fragment>
      <Draggable
        onStop={(event, stopData) => {
          setDragPosition({ x: stopData.lastX, y: stopData.lastY });
        }}
        onStart={() => {
          if (dragFlag) {
            setBounds();
          }
        }}
        bounds={draggableBounds}
        position={dragPosition}
        handle=".toolbar"
      >
        <Modal
          isOpen={props.machineModal}
          toggle={(flag) => {
            setDragPosition({ x: 0, y: 0 });
            props.machineModalToggle(flag);
          }}
          modalClassName={`${props.rtl.direction}-support`}
          className={`modal-dialog--success ${modalClass}`}
          size="md"
          backdrop="static"
          keyboard
          scrollable={false}
        >
          <div className="toolbar grabCursor modal__header">
            <button
              className="lnr lnr-cross modal__close-btn"
              type="button"
              onClick={() => {
                setDragPosition({ x: 0, y: 0 });
                props.machineModalToggle();
              }}
            />
            <h4 className="text-modal  modal__title">
              {t(props.machineModalContent)}
            </h4>
          </div>

          <ModalBody className="modal__body table-padding">
            <div>
              <ReactTableWithoutPagination
                nestedModal={false}
                columns={header}
                data={data}
                selectedRowId={selectedRowId}
                setselectedRow={setselectedRow}
                tableConfiguration={tableConfiguration}
              />
            </div>
          </ModalBody>

          <Button
            type="button"
            color="success"
            className="Full_Width mb-3 mx-4"
            onClick={() => {
              submitHandler();
            }}
          >
            {t("submit")}
          </Button>
        </Modal>
      </Draggable>
    </React.Fragment>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl,
  SelectedRows: state.system.SelectedRows,
  allHolidayProfiles: state.holidayProfiles.allHolidayProfiles,
  allWorkingSchedules: state.workingSchedules.allWorkingSchedules,
});

const mapDispatchToProps = (dispatch) => ({
  machineBulkUpdate: (data, gridState) =>
    dispatch(machineActions.machineBulkUpdate(data, gridState)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(MachineBulkUpdateModal);
