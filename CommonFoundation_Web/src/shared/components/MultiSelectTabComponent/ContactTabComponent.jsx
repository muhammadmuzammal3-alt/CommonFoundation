import React, { useState, useEffect } from "react";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import { customToast } from "../..";
import Protect from "../RBAC-HOC/Wrapper";
import DragableModal from "../DragableModal/DragableModal";
import { Container, Row, Col, Button, ButtonGroup } from "reactstrap";
import { GLOBAL_TABLE_ACTIONS, SCREEN_ELEMENT_TYPES } from "../../../system";
import ReactTableWithoutPagination from "../Table/ReactTableWithoutPagination";

let SelectedRows = [];

const ContactTabComponent = (props) => {
  const { t } = useTranslation("common");

  const [isSelected, setIsSelected] = useState(true);
  const [modal, setModal] = useState(false);
  const [values, setValues] = useState([]);
  const [uniqueValues, setUniqueValues] = useState([]);

  const {
    gridConfiguration,
    multiSelectGridConfiguration,
    tableHeaders,
    elementPrivilegesKeys,
    headerTitle,
    toastMessage,
    gridData,
    gridAllData,
    setGridData,
    isDisabled,
  } = props;

  const toggle = (flag) => {
    if (flag) setIsSelected(true);
    setModal(!modal);
  };

  const setSelectedRows = (data) => {
    if (isSelected) SelectedRows = data;
  };

  const resetModalData = () => {
    SelectedRows = [];
    setIsSelected(false);
  };

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      const remainingData = values.filter((x) => x.id !== data.id);
      setGridData(remainingData);

      const uniqueValues = gridAllData.filter((f) =>
        remainingData.every((u) => u.id !== f.id)
      );
      setUniqueValues(uniqueValues);
    }
  };

  const handleSubmit = () => {
    if (SelectedRows.length < 1) {
      customToast(t(toastMessage), toast.TYPE.ERROR);
      return;
    }

    let updatedValues = [];
    gridAllData.forEach((x) => {
      if (SelectedRows.includes(x.id)) {
        updatedValues.push(x);
      }
    });

    updatedValues = [...updatedValues, ...gridData];

    const uniqueValues = gridAllData.filter((f) =>
      updatedValues.every((u) => u.id !== f.id)
    );

    setUniqueValues(uniqueValues);
    setGridData(updatedValues);

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    setValues([...gridData]);
  }, [gridData]);

  useEffect(() => {
    let uniqueValues = [];
    if (gridData.length > 0) {
      uniqueValues = gridAllData.filter((f) =>
        [...gridData].every((u) => u.id !== f.id)
      );
      setUniqueValues(uniqueValues);
    } else {
      setUniqueValues(gridAllData);
    }
    //eslint-disable-next-line
  }, [gridData, gridAllData]);

  return (
    <>
      <div className="">
        <div className="row m-0">
          <div className="col p-0">
            <ButtonGroup className="pull-right">
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName={elementPrivilegesKeys.btnAdd}
              >
                <Button
                  disabled={isDisabled}
                  color="success"
                  onClick={() => {
                    toggle(true);
                  }}
                >
                  <i className="fa  fa-plus" />
                </Button>
                <Button
                  disabled={isDisabled}
                  color="success"
                  onClick={() => {
                    toggle(true);
                  }}
                >
                  <i className="fa  fa-user-plus" />
                </Button>
              </Protect>
            </ButtonGroup>
          </div>
        </div>

        <Protect
          itemType={SCREEN_ELEMENT_TYPES.TABLE}
          itemName={elementPrivilegesKeys.grid}
        >
          <ReactTableWithoutPagination
            disabled={isDisabled}
            getData={getColumnData}
            columns={[...tableHeaders]}
            data={[...values]}
            tableConfiguration={gridConfiguration}
            itemName={elementPrivilegesKeys.btnDelete}
          />
        </Protect>
      </div>
      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={toggle}
        modal={modal}
        headerTitle={t(headerTitle)}
      >
        <Container>
          <Row>
            <Col>
              <div className="form-height-without-tabs scrollable">
                <ReactTableWithoutPagination
                  nestedModal
                  getData={getColumnData}
                  columns={[...tableHeaders]}
                  data={[...uniqueValues]}
                  tableConfiguration={multiSelectGridConfiguration}
                  setSelectedMachineRows={setSelectedRows}
                />
              </div>
              <hr />
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_submit"
              >
                <Button
                  type="submit"
                  className="submit-button"
                  color="success"
                  onClick={() => {
                    handleSubmit();
                  }}
                  disabled={isDisabled}
                >
                  {t("submit")}
                </Button>
              </Protect>
            </Col>
          </Row>
        </Container>
      </DragableModal>
    </>
  );
};

export default ContactTabComponent;
